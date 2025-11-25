using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF3Assm.Migrations
{
    /// <inheritdoc />
    public partial class model000 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteRoute_AirCrafts_AirCraftId",
                table: "RouteRoute");

            migrationBuilder.DropForeignKey(
                name: "FK_RouteRoute_Route_RouteId",
                table: "RouteRoute");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RouteRoute",
                table: "RouteRoute");

            migrationBuilder.RenameTable(
                name: "RouteRoute",
                newName: "AirCraftRoute");

            migrationBuilder.RenameIndex(
                name: "IX_RouteRoute_AirCraftId",
                table: "AirCraftRoute",
                newName: "IX_AirCraftRoute_AirCraftId");

            migrationBuilder.AddColumn<DateTime>(
                name: "Arrival",
                table: "AirCraftRoute",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "Departure",
                table: "AirCraftRoute",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "Duration",
                table: "AirCraftRoute",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<int>(
                name: "Num_of_Passengers",
                table: "AirCraftRoute",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "AirCraftRoute",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AirCraftRoute",
                table: "AirCraftRoute",
                columns: new[] { "RouteId", "AirCraftId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AirCraftRoute_AirCrafts_AirCraftId",
                table: "AirCraftRoute",
                column: "AirCraftId",
                principalTable: "AirCrafts",
                principalColumn: "AirCraftId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AirCraftRoute_Route_RouteId",
                table: "AirCraftRoute",
                column: "RouteId",
                principalTable: "Route",
                principalColumn: "RouteId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AirCraftRoute_AirCrafts_AirCraftId",
                table: "AirCraftRoute");

            migrationBuilder.DropForeignKey(
                name: "FK_AirCraftRoute_Route_RouteId",
                table: "AirCraftRoute");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AirCraftRoute",
                table: "AirCraftRoute");

            migrationBuilder.DropColumn(
                name: "Arrival",
                table: "AirCraftRoute");

            migrationBuilder.DropColumn(
                name: "Departure",
                table: "AirCraftRoute");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "AirCraftRoute");

            migrationBuilder.DropColumn(
                name: "Num_of_Passengers",
                table: "AirCraftRoute");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "AirCraftRoute");

            migrationBuilder.RenameTable(
                name: "AirCraftRoute",
                newName: "RouteRoute");

            migrationBuilder.RenameIndex(
                name: "IX_AirCraftRoute_AirCraftId",
                table: "RouteRoute",
                newName: "IX_RouteRoute_AirCraftId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RouteRoute",
                table: "RouteRoute",
                columns: new[] { "RouteId", "AirCraftId" });

            migrationBuilder.AddForeignKey(
                name: "FK_RouteRoute_AirCrafts_AirCraftId",
                table: "RouteRoute",
                column: "AirCraftId",
                principalTable: "AirCrafts",
                principalColumn: "AirCraftId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RouteRoute_Route_RouteId",
                table: "RouteRoute",
                column: "RouteId",
                principalTable: "Route",
                principalColumn: "RouteId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
