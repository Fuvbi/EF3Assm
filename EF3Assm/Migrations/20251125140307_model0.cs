using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF3Assm.Migrations
{
    /// <inheritdoc />
    public partial class model0 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Airlines_Airline",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_Airline",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Airline",
                table: "Transactions");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_AirlineId",
                table: "Transactions",
                column: "AirlineId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Airlines_AirlineId",
                table: "Transactions",
                column: "AirlineId",
                principalTable: "Airlines",
                principalColumn: "AirlineId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Airlines_AirlineId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_AirlineId",
                table: "Transactions");

            migrationBuilder.AddColumn<int>(
                name: "Airline",
                table: "Transactions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_Airline",
                table: "Transactions",
                column: "Airline");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Airlines_Airline",
                table: "Transactions",
                column: "Airline",
                principalTable: "Airlines",
                principalColumn: "AirlineId");
        }
    }
}
