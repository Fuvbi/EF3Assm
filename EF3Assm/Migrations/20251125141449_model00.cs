using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF3Assm.Migrations
{
    /// <inheritdoc />
    public partial class model00 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
