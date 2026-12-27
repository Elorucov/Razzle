using ELOR.Razzle.Data;
using ELOR.Razzle.Models;
using Microsoft.Data.Sqlite;
using System.Security.Cryptography;
using System.Text.Json;

namespace ELOR.Razzle.Services.Infrastructure
{
    public sealed class SessionManager
    {
        private readonly AccessTokenService _tokenService;
        private readonly DatabaseManager _database;
        private readonly uint _lifetimeSeconds; // 0 = non-expiring

        public SessionManager(AccessTokenService tokenService, DatabaseManager database, IConfiguration configuration)
        {
            _tokenService = tokenService;
            _database = database;
            _lifetimeSeconds = configuration.GetValue("Auth:TokenLifetimeSeconds", (uint)0);
        }

        public (string token, long ExpiresIn) Create(UserEntry user, byte[] dek)
        {
            var expiresIn = _lifetimeSeconds > 0
                ? DateTimeOffset.UtcNow.ToUnixTimeSeconds() + _lifetimeSeconds
                : 0L;

            Session session = new(user.Id, user.DbFile, dek, expiresIn);
            var token = _tokenService.Create(JsonSerializer.SerializeToUtf8Bytes(session));
            return (token, expiresIn);
        }

        public Session Get(string token)
        {
            Session session = _tokenService.Decode<Session>(token);
            if (session == null) return null;
            if (session.ExpiresIn == 0 || session.ExpiresIn > DateTimeOffset.UtcNow.ToUnixTimeSeconds()) return session;
            Shutdown(session);
            return null;
        }

        public void Shutdown(Session session)
        {
            using var db = _database.Create(session.DbFile, session.Dek);
            SqliteConnection.ClearPool(db);
            CryptographicOperations.ZeroMemory(session.Dek);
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