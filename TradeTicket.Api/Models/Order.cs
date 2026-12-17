namespace TradeTicket.Api.Models;

public class Order
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string Symbol { get; set;} = string.Empty;
    public OrderSide Side { get; set;}
    public int Quantity { get; set;}
    public decimal Price { get; set;}
    public string IdempotencyKey { get; set;} = string.Empty;
    public DateTime CreatedAt { get; set;} = DateTime.UtcNow;
}