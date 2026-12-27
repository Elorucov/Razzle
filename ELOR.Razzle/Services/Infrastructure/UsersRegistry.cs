using ELOR.Razzle.Models;
using System.Collections.Concurrent;
using System.Text.Json;

namespace ELOR.Razzle.Services.Infrastructure
{
    public sealed class UsersRegistry(string dataDir)
    {
        private string FilePath => Path.Combine(dataDir, "users");
        private readonly SemaphoreSlim _lock = new(1, 1);
        private readonly ConcurrentDictionary<Guid, string> _idUsernameMap = new ConcurrentDictionary<Guid, string>();
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            WriteIndented = true,
            RespectRequiredConstructorParameters = true,
            RespectNullableAnnotations = true
        };

        public async Task<UserEntry> FindAsync(string username)
        {
            await _lock.WaitAsync();
            try
            {
                var users = await LoadAsync();
                var user = users.Find(u => Same(u.Username, username));
                if (user != null)
                {
                    _idUsernameMap.TryAdd(user.Id, user.Username);
                    return user;
                }
                return null;
            }
            finally { _lock.Release(); }
        }

        public bool TryGetUsername(Guid id, out string username) => _idUsernameMap.TryGetValue(id, out username);

        public async Task<bool> TryAddAsync(UserEntry user)
        {
            await _lock.WaitAsync();
            try
            {
                var users = await LoadAsync();
                if (users.Exists(u => Same(u.Username, user.Username))) return false;
                users.Add(user);
                await SaveAsync(users);
                _idUsernameMap.TryAdd(user.Id, user.Username);
                return true;
            }
            finally { _lock.Release(); }
        }

        public async Task UpdateAsync(UserEntry user)
        {
            await _lock.WaitAsync();
            try
            {
                var users = await LoadAsync();
                int i = users.FindIndex(u => u.Id == user.Id);
                if (i < 0) throw new KeyNotFoundException("User not found");
                users[i] = user;
                await SaveAsync(users);
                _idUsernameMap.AddOrUpdate(user.Id, user.Username, (key, old) => user.Username);
            }
            finally { _lock.Release(); }
        }

        private static bool Same(string a, string b) =>
            string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

        private async Task<List<UserEntry>> LoadAsync()
        {
            if (!File.Exists(FilePath)) return new List<UserEntry>();
            await using var stream = File.OpenRead(FilePath);
            return await JsonSerializer.DeserializeAsync<List<UserEntry>>(stream, Json)
                   ?? throw new InvalidDataException("Users registry file contains an invalid data");
        }

        private async Task SaveAsync(List<UserEntry> data)
        {
            string tmp = FilePath + ".tmp";
            await using (var stream = File.Create(tmp))
            {
                await JsonSerializer.SerializeAsync(stream, data, Json);
                stream.Flush(flushToDisk: true);
            }
            File.Move(tmp, FilePath, overwrite: true);
        }
    }
}