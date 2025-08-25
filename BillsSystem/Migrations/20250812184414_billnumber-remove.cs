using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BillsSystem.Migrations
{
    /// <inheritdoc />
    public partial class billnumberremove : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BillNumber",
                table: "SalesInvoices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BillNumber",
                table: "SalesInvoices",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
