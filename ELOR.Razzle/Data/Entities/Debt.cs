using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.Data.Entities
{
    public sealed class Debt
    {
        public uint Id { get; set; }
        public long CreatedAt { get; set; }   // debt creation time in db
        public long OccurredAt { get; set; }  // time the debt was taken/given
        public DebtType Type { get; set; }
        public string Name { get; set; }
        public uint? NoteId { get; set; }
        public long InitialDebt { get; set; } = 0;   // debt at the time of _record creation_, not from the moment the debt was taken/given!
        public long CurrentDebt { get; set; } = 0;

        public Note Note { get; set; } = null;
        public ICollection<CashFlow> CashFlows { get; set; } = new List<CashFlow>();
    }
}