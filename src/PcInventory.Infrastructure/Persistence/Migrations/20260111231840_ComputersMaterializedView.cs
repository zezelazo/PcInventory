using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PcInventory.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ComputersMaterializedView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Computers_CreatedByUserId",
                table: "Computers");

            migrationBuilder.CreateIndex(
                name: "IX_Computers_Keyset",
                table: "Computers",
                columns: new[] { "CreatedAt", "Id" },
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Computers_User_Keyset",
                table: "Computers",
                columns: new[] { "CreatedByUserId", "CreatedAt", "Id" },
                descending: new[] { false, true, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Computers_Keyset",
                table: "Computers");

            migrationBuilder.DropIndex(
                name: "IX_Computers_User_Keyset",
                table: "Computers");

            migrationBuilder.CreateIndex(
                name: "IX_Computers_CreatedByUserId",
                table: "Computers",
                column: "CreatedByUserId");
        }
    }
}
