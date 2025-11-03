using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class StudNum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StudentNumber",
                table: "Users",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "StudentNumber",
                table: "ClearanceApplications",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Users_StudentNumber",
                table: "Users",
                column: "StudentNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Users_StudentNumber",
                table: "Users",
                column: "StudentNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClearanceApplications_StudentNumber",
                table: "ClearanceApplications",
                column: "StudentNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_ClearanceApplications_Users_StudentNumber",
                table: "ClearanceApplications",
                column: "StudentNumber",
                principalTable: "Users",
                principalColumn: "StudentNumber",
                onDelete: ReferentialAction.Cascade);
            // --- INSERT THIS C# CODE INTO YOUR MIGRATION'S Up() METHOD ---

            // 1. Clean up existing Users data. 
            // This updates any existing NULL or empty StudentNumber fields in the Users table 
            // to a unique, non-null value, which is required for the unique index.
            migrationBuilder.Sql(
                @"UPDATE Users
      SET StudentNumber = 'TEMP_S_NUM_' + CAST(Id AS NVARCHAR(10))
      WHERE StudentNumber IS NULL OR StudentNumber = '';"
            );

            // 2. Clean up existing ClearanceApplications data. 
            // This deletes any existing applications that do not have a corresponding User entry 
            // (which is required before the Foreign Key constraint can be added).
            migrationBuilder.Sql(
                @"DELETE FROM ClearanceApplications
      WHERE StudentNumber NOT IN (SELECT StudentNumber FROM Users);"
            );

            // ----------------------------------------------------------------

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClearanceApplications_Users_StudentNumber",
                table: "ClearanceApplications");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Users_StudentNumber",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_StudentNumber",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_ClearanceApplications_StudentNumber",
                table: "ClearanceApplications");

            migrationBuilder.DropColumn(
                name: "StudentNumber",
                table: "Users");

            migrationBuilder.AlterColumn<string>(
                name: "StudentNumber",
                table: "ClearanceApplications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
