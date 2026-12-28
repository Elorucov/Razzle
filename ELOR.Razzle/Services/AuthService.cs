using ELOR.Razzle.DTO.Requests;
using ELOR.Razzle.DTO.Responses;
using ELOR.Razzle.Services.Infrastructure;
using Microsoft.Data.Sqlite;
using System.Security.Cryptography;

namespace ELOR.Razzle.Services
{
    public sealed class AuthService
    {
        private readonly UsersRegistry _registry;
        private readonly SessionManager _sessions;
        private readonly DatabaseManager _database;

        public AuthService(UsersRegistry registry, SessionManager sessions, DatabaseManager database)
        {
            _registry = registry;
            _sessions = sessions;
            _database = database;
        }

        // TODO: more restricted registration (captcha?)
        public async Task<bool> SignUpAsync(SignUpRequest request)
        {
            var username = request.Username;
            var password = request.Password;

            if (await _registry.FindAsync(username) != null) throw ServiceException.UserAlreadyExists();

            var id = Guid.CreateVersion7();
            string dbFile = $"{id:N}.db";
            byte[] dek = KeyVault.NewDataKey();
            try
            {
                var (kdf, key) = await KeyVault.WrapAsync(password, id, dek);

                await _database.InitializeAsync(dbFile, dek, SqliteOpenMode.ReadWriteCreate);

                if (await _registry.TryAddAsync(new(id, username, dbFile, kdf, key))) return true;
                _database.Delete(dbFile, dek); // username is used
                return false;
            }
            finally { CryptographicOperations.ZeroMemory(dek); }
        }

        public async Task<SignInResponse> SignInAsync(SignInRequest request)
        {
            var username = request.Username;
            var password = request.Password;

            var user = await _registry.FindAsync(username);

            if (user == null)
            {
                await KeyVault.DeriveKekAsync(password, KeyVault.NewParameters());
                throw ServiceException.AuthFailed();
            }

            byte[] dek = await KeyVault.TryUnwrapAsync(password, user);
            if (dek == null) throw ServiceException.AuthFailed();

            // Applies new migrations after app updates
            await _database.InitializeAsync(user.DbFile, dek);

            var (token, expiresIn) = await _sessions.CreateAsync(user, dek);
            CryptographicOperations.ZeroMemory(dek);

            return new SignInResponse
            {
                AccessToken = token,
                ExpiresIn = expiresIn
            };
        }
    }
}