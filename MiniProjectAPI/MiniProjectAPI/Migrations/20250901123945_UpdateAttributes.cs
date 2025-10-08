using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace MiniProjectAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAttributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            /*migrationBuilder.DropColumn(
                name: "AgeEligibility",
                table: "Exibitions");

            migrationBuilder.DropColumn(
                name: "RaceEligibility",
                table: "Exibitions");*/

            /*migrationBuilder.RenameColumn(
                name: "Description",
                table: "Artists",
                newName: "Bio");*/

            migrationBuilder.AddColumn<int>(
                name: "EligibilityId",
                table: "Exibitions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Value",
                table: "ArtPieces",
                type: "decimal(20,2)",
                precision: 20,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "Surname",
                table: "Artists",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Artists",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.CreateTable(
                name: "Eligibility",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IncludedRace = table.Column<string>(type: "varchar(1)", nullable: false),
                    ExcludedRace = table.Column<string>(type: "varchar(1)", nullable: false),
                    MinimumAge = table.Column<int>(type: "int", nullable: false),
                    MaximumAge = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Eligibility", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Exibitions_EligibilityId",
                table: "Exibitions",
                column: "EligibilityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Exibitions_Eligibility_EligibilityId",
                table: "Exibitions",
                column: "EligibilityId",
                principalTable: "Eligibility",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exibitions_Eligibility_EligibilityId",
                table: "Exibitions");

            migrationBuilder.DropTable(
                name: "Eligibility");

            migrationBuilder.DropIndex(
                name: "IX_Exibitions_EligibilityId",
                table: "Exibitions");

            migrationBuilder.DropColumn(
                name: "EligibilityId",
                table: "Exibitions");

            migrationBuilder.DropColumn(
                name: "Value",
                table: "ArtPieces");

            migrationBuilder.RenameColumn(
                name: "Bio",
                table: "Artists",
                newName: "Description");

            migrationBuilder.AddColumn<string>(
                name: "AgeEligibility",
                table: "Exibitions",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RaceEligibility",
                table: "Exibitions",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Surname",
                table: "Artists",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Artists",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(150)",
                oldMaxLength: 150);
        }
    }
}
