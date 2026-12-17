using TradeTicket.Api.Data;
using TradeTicket.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace TradeTicket.Api.Services;

public class OrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Order> PlaceOrderAsync(PlaceOrderRequest request, string idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new ArgumentException("Idempotency key cannot be null or empty.", nameof(idempotencyKey));
        }

        var existingOrder = await _context.Orders.FirstOrDefaultAsync(o => o.IdempotencyKey == idempotencyKey);
        if (existingOrder != null)
        {
            return existingOrder;
        }

        if (request.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }

        var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.Symbol == request.Symbol);

        if (stock == null)
        {
            throw new ArgumentException($"Stock with symbol {request.Symbol} not found.");
        }
        var account = await _context.Accounts.FindAsync(1) ?? throw new InvalidOperationException("Account not found."); // Assuming a single account with Id = 1 for simplicity
        var holding = await _context.Holdings.FirstOrDefaultAsync(h => h.AccountId == account.Id && h.Symbol == request.Symbol);
        if (request.Side == OrderSide.Buy)
        {
            //work out the cost of the order
            var cost = request.Quantity * stock.Price;
            if (cost > account.Cash)
            {
                throw new InvalidOperationException("Insufficient funds to place the order.");
            }

            account.Cash -= cost;    
          
            if (holding == null)
            {
                holding = new Holding
                {
                    AccountId = account.Id,
                    Symbol = request.Symbol,
                    Quantity = request.Quantity,
                    AverageCost = stock.Price
                };
                _context.Holdings.Add(holding);
            } else
            {
                holding.AverageCost = ((holding.AverageCost * holding.Quantity) + (stock.Price * request.Quantity)) / (holding.Quantity + request.Quantity);
                holding.Quantity += request.Quantity;
            }
            

        } else if(request.Side == OrderSide.Sell)
        {
            if(holding == null || holding.Quantity < request.Quantity)
            {
                throw new InvalidOperationException("Insufficient holdings to sell the requested quantity.");
            }
            account.Cash += request.Quantity * stock.Price;
            holding.Quantity -= request.Quantity;   
            if(holding.Quantity == 0)
            {
                _context.Holdings.Remove(holding);
            }

        } else 
        {
            throw new ArgumentException("Invalid order side.");
        }
        var order = new Order
            {
                AccountId = account.Id,
                Symbol = request.Symbol,
                Side = request.Side,
                Quantity = request.Quantity,
                Price = stock.Price,
                IdempotencyKey = idempotencyKey
            };

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();
            return order;
        

    }
}
