namespace ELOR.Razzle.Models
{
    public sealed record KdfParameters(string Algorithm, int MemoryKiB, int Iterations, int Parallelism, byte[] Salt);

    // DB encryption key (DEK) encrypted with a key derived from a password (KEK) using AES-256-GCM.
    public sealed record WrappedKey(byte[] Nonce, byte[] Ciphertext, byte[] Tag);

    public sealed record UserEntry(Guid Id, string Username, string DbFile, KdfParameters Kdf, WrappedKey Key);
}
