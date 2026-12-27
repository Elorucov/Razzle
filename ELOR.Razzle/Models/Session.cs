namespace ELOR.Razzle.Models
{
    public sealed record Session(Guid UserId, string DbFile, byte[] Dek, long ExpiresIn);
}
