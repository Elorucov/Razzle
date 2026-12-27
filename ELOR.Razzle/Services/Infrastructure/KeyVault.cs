using ELOR.Razzle.Models;
using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;

namespace ELOR.Razzle.Services.Infrastructure
{
    public static class KeyVault
    {
        private const int KeySize = 32, SaltSize = 16, NonceSize = 12, TagSize = 16;

        // For new records
        public const int MemoryKiB = 32 * 1024, Iterations = 3, Parallelism = 1;

        // Number of concurrent operations
        private static readonly SemaphoreSlim Lock = new(2);

        public static KdfParameters NewParameters() => new(
            "argon2id", MemoryKiB, Iterations, Parallelism,
            RandomNumberGenerator.GetBytes(SaltSize));

        public static byte[] NewDataKey() => RandomNumberGenerator.GetBytes(KeySize);

        public static async Task<byte[]> DeriveKekAsync(string password, KdfParameters p)
        {
            if (p.Algorithm != "argon2id") throw new NotSupportedException($"Unknown KDF: {p.Algorithm}");

            byte[] bytes = Encoding.UTF8.GetBytes(password.Normalize(NormalizationForm.FormC));
            await Lock.WaitAsync();
            try
            {
                using var argon = new Argon2id(bytes)
                {
                    Salt = p.Salt,
                    MemorySize = p.MemoryKiB,
                    Iterations = p.Iterations,
                    DegreeOfParallelism = p.Parallelism
                };
                return await argon.GetBytesAsync(KeySize);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(bytes);
                Lock.Release();
            }
        }

        public static async Task<(KdfParameters Kdf, WrappedKey Key)> WrapAsync(
            string password, Guid userId, byte[] dek)
        {
            var kdf = NewParameters(); // new salt
            byte[] kek = await DeriveKekAsync(password, kdf);
            try
            {
                var nonce = RandomNumberGenerator.GetBytes(NonceSize);
                var cipher = new byte[dek.Length];
                var tag = new byte[TagSize];
                using var aes = new AesGcm(kek, TagSize);

                // userId as associated data: the key cannot be reassigned to another user
                aes.Encrypt(nonce, dek, cipher, tag, userId.ToByteArray());
                return (kdf, new WrappedKey(nonce, cipher, tag));
            }
            finally { CryptographicOperations.ZeroMemory(kek); }
        }

        // Returns DEK or null if password is wrong or data corrupted
        public static async Task<byte[]> TryUnwrapAsync(string password, UserEntry user)
        {
            byte[] kek = await DeriveKekAsync(password, user.Kdf);
            try
            {
                var dek = new byte[user.Key.Ciphertext.Length];
                using var aes = new AesGcm(kek, TagSize);
                aes.Decrypt(user.Key.Nonce, user.Key.Ciphertext, user.Key.Tag, dek, user.Id.ToByteArray());
                return dek;
            }
            catch (AuthenticationTagMismatchException) { return null; }
            finally { CryptographicOperations.ZeroMemory(kek); }
        }
    }
}
