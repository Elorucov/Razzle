using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.DTO
{
    public sealed class MoneyAccountDTO
    {
        public uint Id { get; init; }
        public string Name { get; init; }
        public long OpenedAt { get; init; }
        public MoneyAccountType Type { get; init; }
        public long CurrentBalance { get; init; }
    }
}
