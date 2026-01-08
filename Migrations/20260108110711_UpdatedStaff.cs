using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankSystemWithEF.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedStaff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_Banks_BankId",
                table: "Staffs");

            migrationBuilder.RenameColumn(
                name: "BankId",
                table: "Staffs",
                newName: "BankID");

            migrationBuilder.RenameIndex(
                name: "IX_Staffs_BankId",
                table: "Staffs",
                newName: "IX_Staffs_BankID");

            migrationBuilder.AlterColumn<string>(
                name: "BankID",
                table: "Staffs",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_Banks_BankID",
                table: "Staffs",
                column: "BankID",
                principalTable: "Banks",
                principalColumn: "BankId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_Banks_BankID",
                table: "Staffs");

            migrationBuilder.RenameColumn(
                name: "BankID",
                table: "Staffs",
                newName: "BankId");

            migrationBuilder.RenameIndex(
                name: "IX_Staffs_BankID",
                table: "Staffs",
                newName: "IX_Staffs_BankId");

            migrationBuilder.AlterColumn<string>(
                name: "BankId",
                table: "Staffs",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_Banks_BankId",
                table: "Staffs",
                column: "BankId",
                principalTable: "Banks",
                principalColumn: "BankId");
        }
    }
}
