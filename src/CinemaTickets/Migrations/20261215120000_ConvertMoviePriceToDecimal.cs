using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace cinemaTickets.Migrations;

[DbContext(typeof(cinemaTickets.Data.ApplicationDbContext))]
[Migration("20261215120000_ConvertMoviePriceToDecimal")]
public partial class ConvertMoviePriceToDecimal : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE Actors SET ProfilePictureURL = '/images/placeholder.svg' WHERE ProfilePictureURL LIKE 'http://%' OR ProfilePictureURL LIKE 'https://%';");
        migrationBuilder.Sql("UPDATE Producers SET ProfilePictureURL = '/images/placeholder.svg' WHERE ProfilePictureURL LIKE 'http://%' OR ProfilePictureURL LIKE 'https://%';");
        migrationBuilder.Sql("UPDATE Cinemas SET Logo = '/images/placeholder.svg' WHERE Logo LIKE 'http://%' OR Logo LIKE 'https://%';");
        migrationBuilder.Sql("UPDATE Movies SET ImageURL = '/images/placeholder.svg' WHERE ImageURL LIKE 'http://%' OR ImageURL LIKE 'https://%';");
        migrationBuilder.Sql("UPDATE Movies SET Price = 0 WHERE Price IS NULL;");
        migrationBuilder.Sql("UPDATE Movies SET Name = '' WHERE Name IS NULL; UPDATE Movies SET Description = '' WHERE Description IS NULL; UPDATE Movies SET ImageURL = '/images/placeholder.svg' WHERE ImageURL IS NULL;");

        migrationBuilder.AlterColumn<decimal>(
            name: "Price",
            table: "Movies",
            type: "decimal(10,2)",
            precision: 10,
            scale: 2,
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(double),
            oldType: "float",
            oldNullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<double>(
            name: "Price",
            table: "Movies",
            type: "float",
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(10,2)",
            oldPrecision: 10,
            oldScale: 2);
    }
}
