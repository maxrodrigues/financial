using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Financial.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddInstitutionColumnOnAccountsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "institution",
                table: "accounts",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "institution",
                table: "accounts");
        }
    }
}
