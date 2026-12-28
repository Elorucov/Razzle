using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELOR.Razzle.Data.Migrations
{
    /// <inheritdoc />
    public partial class NoteOccurredTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OccurredAt",
                table: "notes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OccurredAt",
                table: "notes");
        }
    }
}
