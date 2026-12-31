using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.DTO.Requests
{
    public sealed class CashFlowAddRequest : IIdempotentRequest
    {
        public CashFlowType? Type { get; set; } // nullable is required, otherwise the "NotEmpty" validator and "EnumModelBinder" won't work correctly together!
        public uint MoneyAccountId { get; set; }
        public long? OccurredAt { get; set; }
        public long Amount { get; set; }
        public uint TaskId { get; set; }
        public string NoteText { get; set; }
        public List<uint> TagIds { get; set; } = new List<uint>();
        public uint TargetMoneyAccountId { get; set; }
        public uint DebtId { get; set; }
        public string DebtName { get; set; }

        public int RandomId { get; set; }
    }
}
