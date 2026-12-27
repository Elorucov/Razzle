using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.Data.Entities
{
    public sealed class CashFlow
    {
        public uint Id { get; set; }
        public uint NoteId { get; set; }
        public CashFlowType? FlowType { get; set; }
        public long Amount { get; set; }
        public uint MoneyAccountId { get; set; }
        public uint? TargetMoneyAccountId { get; set; } // When FlowType = TransferBetweenAccounts

        public Note Note { get; set; } = null;
        public MoneyAccount MoneyAccount { get; set; } = null;
        public MoneyAccount TargetMoneyAccount { get; set; } = null;
    }
}
