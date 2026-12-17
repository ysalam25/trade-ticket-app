
namespace TradeTicket.Api.Models;
public record PlaceOrderRequest(string Symbol, OrderSide Side, int Quantity);