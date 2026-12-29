using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELOR.Razzle.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "money_accounts",
                columns: table => new
                {
                    Id = table.Column<uint>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CreatedAt = table.Column<long>(type: "INTEGER", nullable: false),
                    OpenedAt = table.Column<long>(type: "INTEGER", nullable: false),
                    Type = table.Column<byte>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    InitialBalance = table.Column<long>(type: "INTEGER", nullable: false),
                    CurrentBalance = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_money_accounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tags",
                columns: table => new
                {
                    Id = table.Column<uint>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Type = table.Column<byte>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_flows",
                columns: table => new
                {
                    Id = table.Column<uint>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CreatedAt = table.Column<long>(type: "INTEGER", nullable: false),
                    OccurredAt = table.Column<long>(type: "INTEGER", nullable: false),
                    FlowType = table.Column<byte>(type: "INTEGER", nullable: false),
                    Amount = table.Column<long>(type: "INTEGER", nullable: false),
                    MoneyAccountId = table.Column<uint>(type: "INTEGER", nullable: false),
                    TargetMoneyAccountId = table.Column<uint>(type: "INTEGER", nullable: true),
                    DebtId = table.Column<uint>(type: "INTEGER", nullable: true),
                    NoteId = table.Column<uint>(type: "INTEGER", nullable: true),
                    TaskId = table.Column<uint>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_flows", x => x.Id);
                    table.CheckConstraint("CK_cash_flows_amount", "\"Amount\" > 0");
                    table.ForeignKey(
                        name: "FK_cash_flows_money_accounts_MoneyAccountId",
                        column: x => x.MoneyAccountId,
                        principalTable: "money_accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cash_flows_money_accounts_TargetMoneyAccountId",
                        column: x => x.TargetMoneyAccountId,
                        principalTable: "money_accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "debts",
                columns: table => new
                {
                    Id = table.Column<uint>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CreatedAt = table.Column<long>(type: "INTEGER", nullable: false),
                    OccurredAt = table.Column<long>(type: "INTEGER", nullable: false),
                    Type = table.Column<byte>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    NoteId = table.Column<uint>(type: "INTEGER", nullable: true),
                    InitialDebt = table.Column<long>(type: "INTEGER", nullable: false),
                    CurrentDebt = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_debts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "notes",
                columns: table => new
                {
                    Id = table.Column<uint>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CreatedAt = table.Column<long>(type: "INTEGER", nullable: false),
                    OccurredAt = table.Column<long>(type: "INTEGER", nullable: false),
                    Flags = table.Column<byte>(type: "INTEGER", nullable: false),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    TaskId = table.Column<uint>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tags_notes",
                columns: table => new
                {
                    TagId = table.Column<uint>(type: "INTEGER", nullable: false),
                    NoteId = table.Column<uint>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tags_notes", x => new { x.TagId, x.NoteId });
                    table.ForeignKey(
                        name: "FK_tags_notes_notes_NoteId",
                        column: x => x.NoteId,
                        principalTable: "notes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tags_notes_tags_TagId",
                        column: x => x.TagId,
                        principalTable: "tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tasks",
                columns: table => new
                {
                    Id = table.Column<uint>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CreatedAt = table.Column<long>(type: "INTEGER", nullable: false),
                    Flags = table.Column<byte>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    CompletedAt = table.Column<long>(type: "INTEGER", nullable: true),
                    CompletionNoteId = table.Column<uint>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tasks_notes_CompletionNoteId",
                        column: x => x.CompletionNoteId,
                        principalTable: "notes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "tags_tasks",
                columns: table => new
                {
                    TagId = table.Column<uint>(type: "INTEGER", nullable: false),
                    TaskId = table.Column<uint>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tags_tasks", x => new { x.TagId, x.TaskId });
                    table.ForeignKey(
                        name: "FK_tags_tasks_tags_TagId",
                        column: x => x.TagId,
                        principalTable: "tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tags_tasks_tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_cash_flows_DebtId",
                table: "cash_flows",
                column: "DebtId");

            migrationBuilder.CreateIndex(
                name: "IX_cash_flows_MoneyAccountId",
                table: "cash_flows",
                column: "MoneyAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_cash_flows_NoteId",
                table: "cash_flows",
                column: "NoteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cash_flows_OccurredAt",
                table: "cash_flows",
                column: "OccurredAt");

            migrationBuilder.CreateIndex(
                name: "IX_cash_flows_TargetMoneyAccountId",
                table: "cash_flows",
                column: "TargetMoneyAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_cash_flows_TaskId_OccurredAt",
                table: "cash_flows",
                columns: new[] { "TaskId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_debts_NoteId",
                table: "debts",
                column: "NoteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_notes_OccurredAt",
                table: "notes",
                column: "OccurredAt");

            migrationBuilder.CreateIndex(
                name: "IX_notes_TaskId_OccurredAt",
                table: "notes",
                columns: new[] { "TaskId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_tags_notes_NoteId",
                table: "tags_notes",
                column: "NoteId");

            migrationBuilder.CreateIndex(
                name: "IX_tags_tasks_TaskId",
                table: "tags_tasks",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_tasks_CompletionNoteId",
                table: "tasks",
                column: "CompletionNoteId");

            migrationBuilder.AddForeignKey(
                name: "FK_cash_flows_debts_DebtId",
                table: "cash_flows",
                column: "DebtId",
                principalTable: "debts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_flows_notes_NoteId",
                table: "cash_flows",
                column: "NoteId",
                principalTable: "notes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_flows_tasks_TaskId",
                table: "cash_flows",
                column: "TaskId",
                principalTable: "tasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_debts_notes_NoteId",
                table: "debts",
                column: "NoteId",
                principalTable: "notes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_notes_tasks_TaskId",
                table: "notes",
                column: "TaskId",
                principalTable: "tasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tasks_notes_CompletionNoteId",
                table: "tasks");

            migrationBuilder.DropTable(
                name: "cash_flows");

            migrationBuilder.DropTable(
                name: "tags_notes");

            migrationBuilder.DropTable(
                name: "tags_tasks");

            migrationBuilder.DropTable(
                name: "debts");

            migrationBuilder.DropTable(
                name: "money_accounts");

            migrationBuilder.DropTable(
                name: "tags");

            migrationBuilder.DropTable(
                name: "notes");

            migrationBuilder.DropTable(
                name: "tasks");
        }
    }
}
