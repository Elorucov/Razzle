using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.DTO.Requests
{
    public sealed class NoteCreateRequest : IIdempotentRequest
    {
        public long? OccurredAt { get; set; }
        public string Text { get; set; }
        public List<uint> TagIds { get; set; } = new List<uint>();
        public CashFlowType? CashFlowType { get; set; }
        public long Amount { get; set; }
        public uint MoneyAccountId { get; set; }
        public uint TargetMoneyAccountId { get; set; }
        public uint TaskId { get; set; }

        public int RandomId { get; set; }
    }

    public sealed class NotesGetRequest
    {
        public List<uint> TagIds { get; set; } = new List<uint>();
        public uint TaskId { get; set; }

        public int Offset { get; set; }
        public int Count { get; set; }
    }
}
