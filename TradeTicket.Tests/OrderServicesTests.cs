using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TradeTicket.Api.Data;
using TradeTicket.Api.Models;
using TradeTicket.Api.Services;

namespace TradeTicket.Tests;

public class OrderServiceTests
{
    // Fresh in-memory database for each test, with the seed data ($10,000 account + 5 stocks)
    private static AppDbContext CreateContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task Buy_WithoutEnoughCash_ThrowsAndSavesNothing()
    {
        // Arrange: 14 TSLA x 720.50 = $10,087 > $10,000
        using var context = CreateContext();
        var service = new OrderService(context);
        var request = new PlaceOrderRequest("TSLA", OrderSide.Buy, 14);

        // Act + Assert: it throws
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.PlaceOrderAsync(request, "key-1"));

        // ...and nothing changed
        Assert.Empty(context.Orders);
        Assert.Equal(10000m, (await context.Accounts.FindAsync(1))!.Cash);
    }

    [Fact]
    public async Task Sell_MoreThanOwned_Throws()
    {
        using var context = CreateContext();
        var service = new OrderService(context);
        var request = new PlaceOrderRequest("AAPL", OrderSide.Sell, 1);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.PlaceOrderAsync(request, "key-2"));
    }

    [Fact]
    public async Task SameKeyTwice_CreatesOneOrderAndChargesOnce()
    {
        using var context = CreateContext();
        var service = new OrderService(context);
        var request = new PlaceOrderRequest("AAPL", OrderSide.Buy, 10);
        
        // Act: place the same order twice with the same idempotency key
        var order1 = await service.PlaceOrderAsync(request, "key-3");
        var order2 = await service.PlaceOrderAsync(request, "key-3");

        // Assert: only one order was created and the account was charged once
        Assert.Equal(order1.Id, order2.Id);
        Assert.Single(context.Orders);
        Assert.Equal(10000m - (10 * 189.50m), (await context.Accounts.FindAsync(1))!.Cash);
    }
}