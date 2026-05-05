using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meter_Management_System.Migrations
{
    /// <inheritdoc />
    public partial class AddMetersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Meter_AspNetUsers_AssignedToUserId",
                table: "Meter");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Meter",
                table: "Meter");

            migrationBuilder.RenameTable(
                name: "Meter",
                newName: "Meters");

            migrationBuilder.RenameIndex(
                name: "IX_Meter_SerialNumber",
                table: "Meters",
                newName: "IX_Meters_SerialNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Meter_AssignedToUserId",
                table: "Meters",
                newName: "IX_Meters_AssignedToUserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Meters",
                table: "Meters",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Meters_AspNetUsers_AssignedToUserId",
                table: "Meters",
                column: "AssignedToUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Meters_AspNetUsers_AssignedToUserId",
                table: "Meters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Meters",
                table: "Meters");

            migrationBuilder.RenameTable(
                name: "Meters",
                newName: "Meter");

            migrationBuilder.RenameIndex(
                name: "IX_Meters_SerialNumber",
                table: "Meter",
                newName: "IX_Meter_SerialNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Meters_AssignedToUserId",
                table: "Meter",
                newName: "IX_Meter_AssignedToUserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Meter",
                table: "Meter",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Meter_AspNetUsers_AssignedToUserId",
                table: "Meter",
                column: "AssignedToUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
