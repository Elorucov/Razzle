using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.Data.Entities
{
    public sealed class CashFlow
    {
        public uint Id { get; set; }
        public long CreatedAt { get; set; } // record creation time in db
        public long OccurredAt { get; set; }  // occurrence time
        public CashFlowType FlowType { get; set; }
        public long Amount { get; set; }
        public uint MoneyAccountId { get; set; }
        public uint? TargetMoneyAccountId { get; set; } // When FlowType = TransferBetweenAccounts
        public uint? DebtId { get; set; } // required for debt-related flow types
        public uint? NoteId { get; set; }
        public uint? TaskId { get; set; }

        public Note Note { get; set; } = null;
        public Debt Debt { get; set; } = null;
        public TaskEntity Task { get; set; } = null;
        public MoneyAccount MoneyAccount { get; set; } = null;
        public MoneyAccount TargetMoneyAccount { get; set; } = null;
    }
}