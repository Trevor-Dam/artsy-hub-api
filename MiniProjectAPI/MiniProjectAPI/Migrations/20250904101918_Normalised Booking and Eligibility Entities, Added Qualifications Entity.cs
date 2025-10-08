using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniProjectAPI.Migrations
{
    /// <inheritdoc />
    public partial class NormalisedBookingandEligibilityEntitiesAddedQualificationsEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Exibitions_ExibitionId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Displays_Exibitions_ExibitionID",
                table: "Displays");

            migrationBuilder.DropForeignKey(
                name: "FK_Exibitions_Eligibility_EligibilityId",
                table: "Exibitions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Exibitions",
                table: "Exibitions");

            migrationBuilder.DropIndex(
                name: "IX_Exibitions_EligibilityId",
                table: "Exibitions");

            migrationBuilder.DropColumn(
                name: "EligibilityId",
                table: "Exibitions");

            migrationBuilder.RenameTable(
                name: "Exibitions",
                newName: "Exhibitions");

            migrationBuilder.RenameColumn(
                name: "DateTime",
                table: "Exhibitions",
                newName: "StartDateTime");

            migrationBuilder.AddColumn<string>(
                name: "ExcludedGender",
                table: "Eligibility",
                type: "varchar(1)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IncludedGender",
                table: "Eligibility",
                type: "varchar(1)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDateTime",
                table: "Exhibitions",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_Exhibitions",
                table: "Exhibitions",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Qualifications",
                columns: table => new
                {
                    EligibilityId = table.Column<int>(type: "int", nullable: false),
                    ExibitionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Qualifications", x => new { x.EligibilityId, x.ExibitionId });
                    table.ForeignKey(
                        name: "FK_Qualifications_Eligibility_EligibilityId",
                        column: x => x.EligibilityId,
                        principalTable: "Eligibility",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Qualifications_Exhibitions_ExibitionId",
                        column: x => x.ExibitionId,
                        principalTable: "Exhibitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Qualifications_ExibitionId",
                table: "Qualifications",
                column: "ExibitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Exhibitions_ExibitionId",
                table: "Bookings",
                column: "ExibitionId",
                principalTable: "Exhibitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Displays_Exhibitions_ExibitionID",
                table: "Displays",
                column: "ExibitionID",
                principalTable: "Exhibitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Exhibitions_ExibitionId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Displays_Exhibitions_ExibitionID",
                table: "Displays");

            migrationBuilder.DropTable(
                name: "Qualifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Exhibitions",
                table: "Exhibitions");

            migrationBuilder.DropColumn(
                name: "ExcludedGender",
                table: "Eligibility");

            migrationBuilder.DropColumn(
                name: "IncludedGender",
                table: "Eligibility");

            migrationBuilder.DropColumn(
                name: "EndDateTime",
                table: "Exhibitions");

            migrationBuilder.RenameTable(
                name: "Exhibitions",
                newName: "Exibitions");

            migrationBuilder.RenameColumn(
                name: "StartDateTime",
                table: "Exibitions",
                newName: "DateTime");

            migrationBuilder.AddColumn<int>(
                name: "EligibilityId",
                table: "Exibitions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Exibitions",
                table: "Exibitions",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Exibitions_EligibilityId",
                table: "Exibitions",
                column: "EligibilityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Exibitions_ExibitionId",
                table: "Bookings",
                column: "ExibitionId",
                principalTable: "Exibitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Displays_Exibitions_ExibitionID",
                table: "Displays",
                column: "ExibitionID",
                principalTable: "Exibitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Exibitions_Eligibility_EligibilityId",
                table: "Exibitions",
                column: "EligibilityId",
                principalTable: "Eligibility",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
