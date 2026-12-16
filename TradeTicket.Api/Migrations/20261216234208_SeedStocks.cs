using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TradeTicket.Api.Migrations;

/// <inheritdoc />
public partial class _20261216234208_SeedStocks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Stocks",
            columns: new[] { "Id", "Name", "Price", "Symbol" },
            values: new object[,]
            {
                { 1, "Apple Inc.", 189.50m, "AAPL" },
                { 2, "Alphabet Inc.", 134.20m, "GOOGL" },
                { 3, "Microsoft Corporation", 299.10m, "MSFT" },
                { 4, "Amazon.com, Inc.", 145.30m, "AMZN" },
                { 5, "Tesla, Inc.", 720.50m, "TSLA" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Stocks",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Stocks",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Stocks",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Stocks",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Stocks",
            keyColumn: "Id",
            keyValue: 5);
    }
}
