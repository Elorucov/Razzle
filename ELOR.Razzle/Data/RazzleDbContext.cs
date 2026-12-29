using ELOR.Razzle.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ELOR.Razzle.Data
{
    public sealed class RazzleDbContext : DbContext
    {
        public RazzleDbContext(DbContextOptions<RazzleDbContext> options) : base(options)
        {

        }

        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<MoneyAccount> MoneyAccounts => Set<MoneyAccount>();
        public DbSet<Debt> Debts => Set<Debt>();
        public DbSet<TaskEntity> Tasks => Set<TaskEntity>();
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<CashFlow> CashFlows => Set<CashFlow>();
        public DbSet<TagNote> TagNotes => Set<TagNote>();
        public DbSet<TagTask> TagTasks => Set<TagTask>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tag>(e =>
            {
                e.ToTable("tags");
                e.HasKey(t => t.Id);
                e.Property(t => t.Id).ValueGeneratedOnAdd();
                e.Property(t => t.Type).IsRequired();
                e.Property(t => t.Name).IsRequired().HasMaxLength(64);
            });

            modelBuilder.Entity<MoneyAccount>(e =>
            {
                e.ToTable("money_accounts");
                e.HasKey(t => t.Id);
                e.Property(t => t.Id).ValueGeneratedOnAdd();
                e.Property(c => c.CreatedAt).IsRequired();
                e.Property(c => c.OpenedAt).IsRequired();
                e.Property(t => t.Type).IsRequired();
                e.Property(t => t.Name).IsRequired().HasMaxLength(64);
                e.Property(t => t.InitialBalance).IsRequired();
                e.Property(t => t.CurrentBalance);
            });

            modelBuilder.Entity<Debt>(e =>
            {
                e.ToTable("debts");
                e.HasKey(t => t.Id);
                e.Property(t => t.Id).ValueGeneratedOnAdd();
                e.Property(c => c.CreatedAt).IsRequired();
                e.Property(c => c.OccurredAt).IsRequired();
                e.Property(t => t.Type).IsRequired();
                e.Property(t => t.Name).IsRequired().HasMaxLength(128);
                e.Property(c => c.NoteId);
                e.Property(t => t.InitialDebt).IsRequired();
                e.Property(t => t.CurrentDebt);

                e.HasOne(c => c.Note)
                    .WithOne(n => n.Debt)
                    .HasForeignKey<Debt>(c => c.NoteId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .IsRequired(false);

                e.HasIndex(c => c.NoteId).IsUnique();
            });

            modelBuilder.Entity<TaskEntity>(e =>
            {
                e.ToTable("tasks");
                e.HasKey(t => t.Id);
                e.Property(t => t.Id).ValueGeneratedOnAdd();
                e.Property(t => t.CreatedAt).IsRequired();
                e.Property(t => t.Flags).IsRequired();
                e.Property(t => t.Name).IsRequired().HasMaxLength(128);

                e.HasOne(t => t.CompletionNote)
                    .WithMany()
                    .HasForeignKey(t => t.CompletionNoteId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .IsRequired(false);
            });

            modelBuilder.Entity<Note>(e =>
            {
                e.ToTable("notes");
                e.HasKey(n => n.Id);
                e.Property(n => n.Id).ValueGeneratedOnAdd();
                e.Property(n => n.CreatedAt).IsRequired();
                e.Property(n => n.OccurredAt).IsRequired();
                e.Property(n => n.Flags).IsRequired();
                e.Property(n => n.Text).IsRequired();

                e.HasOne(n => n.Task)
                    .WithMany(t => t.Notes)
                    .HasForeignKey(n => n.TaskId)
                    .OnDelete(DeleteBehavior.SetNull) // notes and money history survive
                    .IsRequired(false);

                e.HasIndex(n => n.OccurredAt);
                e.HasIndex(n => new { n.TaskId, n.OccurredAt });
            });

            modelBuilder.Entity<CashFlow>(e =>
            {
                e.ToTable("cash_flows", t => t.HasCheckConstraint("CK_cash_flows_amount", "\"Amount\" > 0"));
                e.HasKey(c => c.Id);
                e.Property(c => c.Id).ValueGeneratedOnAdd();
                e.Property(c => c.NoteId);
                e.Property(c => c.CreatedAt).IsRequired();
                e.Property(c => c.OccurredAt).IsRequired();
                e.Property(c => c.MoneyAccountId).IsRequired();

                e.Property(c => c.FlowType).IsRequired();
                e.HasIndex(c => c.OccurredAt);

                e.HasOne(c => c.MoneyAccount)
                    .WithMany(a => a.CashFlows)
                    .HasForeignKey(c => c.MoneyAccountId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                e.HasOne(c => c.Debt)
                    .WithMany(d => d.CashFlows)
                    .HasForeignKey(c => c.DebtId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);

                e.HasOne(c => c.Task)
                    .WithMany(t => t.CashFlows)
                    .HasForeignKey(c => c.TaskId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .IsRequired(false);

                e.HasIndex(c => new { c.TaskId, c.OccurredAt });

                e.HasOne(t => t.TargetMoneyAccount)
                    .WithMany()
                    .HasForeignKey(t => t.TargetMoneyAccountId)
                    .OnDelete(DeleteBehavior.Restrict) // don't lose the account of a cash flow
                    .IsRequired(false);

                e.HasOne(c => c.Note)
                    .WithOne(n => n.CashFlow)
                    .HasForeignKey<CashFlow>(c => c.NoteId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .IsRequired(false);

                e.HasIndex(c => c.NoteId).IsUnique();
            });

            modelBuilder.Entity<TagNote>(e =>
            {
                e.ToTable("tags_notes");
                e.HasKey(tn => new { tn.TagId, tn.NoteId });

                e.HasOne(tn => tn.Tag)
                    .WithMany(t => t.TagNotes)
                    .HasForeignKey(tn => tn.TagId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(tn => tn.Note)
                    .WithMany(n => n.TagNotes)
                    .HasForeignKey(tn => tn.NoteId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TagTask>(e =>
            {
                e.ToTable("tags_tasks");
                e.HasKey(tt => new { tt.TagId, tt.TaskId });

                e.HasOne(tt => tt.Tag)
                    .WithMany(t => t.TagTasks)
                    .HasForeignKey(tt => tt.TagId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(tt => tt.Task)
                    .WithMany(t => t.TagTasks)
                    .HasForeignKey(tt => tt.TaskId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}