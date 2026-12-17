namespace TradeTicket.Api.Models;

public class Holding
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string Symbol { get; set;} = string.Empty;
    public int Quantity { get; set;}
    public decimal AverageCost { get; set;}
}