using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELOR.Razzle.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoneyAccountBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CurrentBalance",
                table: "money_accounts",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "InitialBalance",
                table: "money_accounts",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentBalance",
                table: "money_accounts");

            migrationBuilder.DropColumn(
                name: "InitialBalance",
                table: "money_accounts");
        }
    }
}
