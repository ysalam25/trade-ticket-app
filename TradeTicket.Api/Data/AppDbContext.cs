using Microsoft.EntityFrameworkCore;
using TradeTicket.Api.Models;

namespace TradeTicket.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Stock> Stocks => Set<Stock>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Stock>().HasData(
        new Stock { Id = 1, Symbol = "AAPL", Name = "Apple Inc.", Price = 189.50m },
        new Stock { Id = 2, Symbol = "GOOGL", Name = "Alphabet Inc.", Price = 134.20m },
        new Stock { Id = 3, Symbol = "MSFT", Name = "Microsoft Corporation", Price = 299.10m },
        new Stock { Id = 4, Symbol = "AMZN", Name = "Amazon.com, Inc.", Price = 145.30m },
        new Stock { Id = 5, Symbol = "TSLA", Name = "Tesla, Inc.", Price = 720.50m }
    );
}
}