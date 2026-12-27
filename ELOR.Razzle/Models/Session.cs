namespace ELOR.Razzle.Models
{
    public sealed record Session(Guid UserId, string DbFile, byte[] Dek);
    public sealed record SessionRecord(Guid UserId, string DbFile, long ExpiresIn, WrappedKey Key);
    public sealed record SessionInToken(Guid SessionId, Guid UserId, long ExpiresIn, byte[] Secret);
}
