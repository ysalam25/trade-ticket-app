namespace TradeTicket.Api.Models;
public record HoldingDto(string Symbol, int Quantity, decimal AverageCost,
                         decimal CurrentPrice, decimal MarketValue, decimal ProfitLoss);

public record PortfolioDto(decimal Cash, List<HoldingDto> Holdings, decimal TotalValue);