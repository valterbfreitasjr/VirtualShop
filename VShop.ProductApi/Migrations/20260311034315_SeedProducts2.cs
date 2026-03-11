using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VShop.ProductApi.Migrations
{
    public partial class SeedProducts2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Products(Name, Price, Description, Stock, ImageUrl, CategoryId)"
                + "VALUES('Celular',1999.90, 'Celular Samsung', 5, 'https://image.url', 1)"); ;

            migrationBuilder.Sql("INSERT INTO Products(Name, Price, Description, Stock, ImageUrl, CategoryId)"
                + "VALUES('Mizuno Stratos 3', 599.90, 'Tênis Corrida', 8, 'https://image2.url', 2)");

            migrationBuilder.Sql("INSERT INTO Products(Name, Price, Description, Stock, ImageUrl, CategoryId)"
                + "VALUES('Palmito', 39.90, 'Palmito OKA!', 15, 'https://image3.url', 3)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Produts");
        }
    }
}
