using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookLand.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryNormalizedUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NormalizedName",
                table: "Categories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                computedColumnSql: "UPPER(LTRIM(RTRIM([Name])))",
                stored: true);

            migrationBuilder.AddColumn<string>(
                name: "NormalizedSlug",
                table: "Categories",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                computedColumnSql: "UPPER(LTRIM(RTRIM([Slug])))",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "UX_Categories_NormalizedName",
                table: "Categories",
                column: "NormalizedName",
                unique: true,
                filter: "[SoftDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "UX_Categories_NormalizedSlug",
                table: "Categories",
                column: "NormalizedSlug",
                unique: true,
                filter: "[SoftDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Categories_NormalizedName",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "UX_Categories_NormalizedSlug",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "NormalizedName",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "NormalizedSlug",
                table: "Categories");
        }
    }
}
