using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.Data.Entities
{
    public class MoneyAccount
    {
        public uint Id { get; set; }
        public MoneyAccountType Type { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<CashFlow> CashFlows { get; set; } = new List<CashFlow>();
    }
}
