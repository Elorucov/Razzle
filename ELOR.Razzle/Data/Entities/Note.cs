using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.Data.Entities
{
    public sealed class Note
    {
        public uint Id { get; set; }
        public long CreatedAt { get; set; }   // note creation time in db
        public long OccurredAt { get; set; }  // the time when the event described in the note occurred
        public NoteFlags Flags { get; set; }
        public string Text { get; set; } = string.Empty;
        public uint? TaskId { get; set; }
        public TaskEntity Task { get; set; }
        public CashFlow CashFlow { get; set; }
        public Debt Debt { get; set; }

        public ICollection<TagNote> TagNotes { get; set; } = new List<TagNote>();
    }
}
