using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StoreApp.Web.Migrations;

/// <inheritdoc />
public partial class _20261209172800_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: false),
                Category = table.Column<string>(type: "TEXT", nullable: false),
                Price = table.Column<decimal>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "Products",
            columns: new[] { "Id", "Category", "Description", "Name", "Price" },
            values: new object[,]
            {
                { 1, "", "The latest iPhone model with advanced features and improved performance.", "Apple iPhone 15", 999.99m },
                { 2, "", "A high-end Android smartphone with a stunning display and powerful camera.", "Samsung Galaxy S23", 899.99m },
                { 3, "", "Noise-canceling wireless headphones with exceptional sound quality.", "Sony WH-1000XM4", 349.99m },
                { 4, "", "A premium ultrabook with a sleek design and excellent performance.", "Dell XPS 13", 1199.99m },
                { 5, "", "A powerful laptop with a high-resolution Retina display and long battery life.", "Apple MacBook Pro", 1999.99m },
                { 6, "", "A flagship Android smartphone with a clean interface and great camera capabilities.", "Google Pixel 7", 799.99m }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Products");
    }
}
