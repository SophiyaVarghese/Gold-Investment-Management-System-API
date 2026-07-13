using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoldRateAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseCommissionTablesTwo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSchemeActive",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSchemeActive",
                table: "Users");
        }
    }
}
