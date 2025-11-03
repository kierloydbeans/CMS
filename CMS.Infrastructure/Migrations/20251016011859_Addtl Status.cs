using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddtlStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountingStatus",
                table: "ClearanceApplications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LaboratoryStatus",
                table: "ClearanceApplications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OverallClearanceStatus",
                table: "ClearanceApplications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RegistrarStatus",
                table: "ClearanceApplications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountingStatus",
                table: "ClearanceApplications");

            migrationBuilder.DropColumn(
                name: "LaboratoryStatus",
                table: "ClearanceApplications");

            migrationBuilder.DropColumn(
                name: "OverallClearanceStatus",
                table: "ClearanceApplications");

            migrationBuilder.DropColumn(
                name: "RegistrarStatus",
                table: "ClearanceApplications");
        }
    }
}
