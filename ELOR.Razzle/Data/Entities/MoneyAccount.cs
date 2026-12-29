using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.Data.Entities
{
    public class MoneyAccount
    {
        public uint Id { get; set; }
        public long CreatedAt { get; set; }   // account creation time in db
        public long OpenedAt { get; set; }    // account opening time
        public MoneyAccountType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public long InitialBalance { get; set; } = 0;
        public long CurrentBalance { get; set; } = 0;

        public ICollection<CashFlow> CashFlows { get; set; } = new List<CashFlow>();
    }
}
