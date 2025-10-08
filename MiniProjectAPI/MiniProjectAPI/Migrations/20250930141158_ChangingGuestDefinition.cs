using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniProjectAPI.Migrations
{
    /// <inheritdoc />
    public partial class ChangingGuestDefinition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_guests_Email",
                table: "guests");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "guests",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "guests",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.CreateIndex(
                name: "IX_guests_Email",
                table: "guests",
                column: "Email",
                unique: true);
        }
    }
}
