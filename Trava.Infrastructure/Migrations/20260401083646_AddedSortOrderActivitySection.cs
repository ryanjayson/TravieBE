using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Trava.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedSortOrderActivitySection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SortOrder",
                table: "ItinerarySections",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "ItinerarySections");
        }
    }
}
