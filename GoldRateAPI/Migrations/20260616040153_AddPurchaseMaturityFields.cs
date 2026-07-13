using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoldRateAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseMaturityFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CycleNumber",
                table: "Purchases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "RedeemedAt",
                table: "Purchases",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CycleNumber",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "RedeemedAt",
                table: "Purchases");
        }
    }
}
