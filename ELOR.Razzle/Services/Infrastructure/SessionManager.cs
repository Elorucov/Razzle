using ELOR.Razzle.Data;
using ELOR.Razzle.Models;
using Microsoft.Data.Sqlite;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text.Json;

namespace ELOR.Razzle.Services.Infrastructure
{
    public sealed class SessionManager
    {
        private const string FileName = "sessions";
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            WriteIndented = true,
            RespectRequiredConstructorParameters = true,
            RespectNullableAnnotations = true
        };

        private readonly AccessTokenProvider _tokenService;
        private readonly DatabaseManager _database;
        private readonly ILogger<SessionManager> _logger;
        private readonly uint _lifetimeSeconds; // 0 = non-expiring
        private readonly SemaphoreSlim _lock = new(1, 1);
        private ConcurrentDictionary<Guid, SessionRecord> _sessions = new();

        private static string FilePath => Path.Combine(AppContext.BaseDirectory, "data", FileName); // mmm, dirty hack, нужно вынести "data" в константу.
        private static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        private static bool IsExpired(long expiresAt) => expiresAt != 0 && expiresAt <= Now;

        public SessionManager(AccessTokenProvider tokenService, DatabaseManager database, IConfiguration configuration, ILogger<SessionManager> logger)
        {
            _tokenService = tokenService;
            _database = database;
            _logger = logger;
            _lifetimeSeconds = configuration.GetValue("Auth:TokenLifetimeSeconds", (uint)0);
        }

        public async Task<(string token, long ExpiresIn)> CreateAsync(UserEntry user, byte[] dek)
        {
            long expiresIn = _lifetimeSeconds > 0 ? Now + _lifetimeSeconds : 0L;
            Guid id = Guid.CreateVersion7();
            byte[] secret = RandomNumberGenerator.GetBytes(32);

            var nonce = RandomNumberGenerator.GetBytes(12);
            var cipher = new byte[dek.Length];
            var tag = new byte[16];
            using (var aes = new AesGcm(secret, tag.Length))
                aes.Encrypt(nonce, dek, cipher, tag, id.ToByteArray());

            _sessions[id] = new(user.Id, user.DbFile, expiresIn, new WrappedKey(nonce, cipher, tag));
            await SaveAsync();

            var token = _tokenService.Create(new SessionInToken(id, user.Id, expiresIn, secret));
            return (token, expiresIn);
        }

        public Session Get(string token)
        {
            var (_, session) = Open(token);
            return session;
        }

        // Logout
        public async Task ShutdownAsync(string token)
        {
            var (id, session) = Open(token);
            if (session == null || !_sessions.TryRemove(id, out _)) return;

            using (var db = _database.Create(session.DbFile, session.Dek))
                SqliteConnection.ClearPool(db);
            await SaveAsync();
        }

        // Call after password change
        public async Task ShutdownAllAsync(Guid userId)
        {
            foreach (var (id, record) in _sessions)
                if (record.UserId == userId) _sessions.TryRemove(id, out _);
            await SaveAsync();
        }

        private (Guid Id, Session Session) Open(string token)
        {
            SessionInToken t = _tokenService.Decode<SessionInToken>(token);
            if (t?.Secret == null || IsExpired(t.ExpiresIn)) return default;
            if (!_sessions.TryGetValue(t.SessionId, out var record) || record.UserId != t.UserId) return default;

            try
            {
                var dek = new byte[record.Key.Ciphertext.Length];
                using var aes = new AesGcm(t.Secret, record.Key.Tag.Length);
                aes.Decrypt(record.Key.Nonce, record.Key.Ciphertext, record.Key.Tag, dek, t.SessionId.ToByteArray());
                return (t.SessionId, new Session(record.UserId, record.DbFile, dek));
            }
            catch (CryptographicException) { return default; }
        }

        // Called once before app.Run()
        public async Task LoadActiveSessionsAsync()
        {
            if (!File.Exists(FilePath))
            {
                _logger.LogInformation("No saved sessions file, starting with no sessions");
                return;
            }

            try
            {
                await using (var stream = File.OpenRead(FilePath))
                {
                    var loaded = await JsonSerializer.DeserializeAsync<Dictionary<Guid, SessionRecord>>(stream, Json) ?? [];
                    _sessions = new(loaded.Where(p => !IsExpired(p.Value.ExpiresIn)));
                }
                _logger.LogInformation("Restored {0} sessions", _sessions.Count);
            }
            catch (JsonException e)
            {
                _logger.LogError(e, "Sessions file is invalid");
            }
        }

        private async Task SaveAsync()
        {
            await _lock.WaitAsync();
            try
            {
                foreach (var (id, record) in _sessions)
                    if (IsExpired(record.ExpiresIn)) _sessions.TryRemove(id, out _);

                string tmp = FilePath + ".tmp";
                await using (var stream = File.Create(tmp))
                {
                    await JsonSerializer.SerializeAsync(stream, _sessions, Json);
                    stream.Flush(flushToDisk: true);
                }
                File.Move(tmp, FilePath, overwrite: true);
            }
            finally { _lock.Release(); }
        }
    }

    public sealed class CurrentSession : IDisposable, IAsyncDisposable
    {
        public string Username { get; private set; } = string.Empty;
        public Session Session { get; private set; }
        public RazzleDbContext DB { get; private set; }

        public bool IsAuthenticated => DB is not null;

        public void Set(string login, Session session, RazzleDbContext db)
        {
            Username = login;
            Session = session;
            DB = db;
        }

        public void Dispose() => DB?.Dispose();
        public ValueTask DisposeAsync() => DB?.DisposeAsync() ?? ValueTask.CompletedTask;
    }
}