using Microsoft.AspNetCore.Mvc;
using TradeTicket.Api.Models;
using TradeTicket.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace TradeTicket.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly AppDbContext _context;

    public PortfolioController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PortfolioDto>> GetPortfolio()
    {
        var account = await _context.Accounts.FindAsync(1);
        if (account == null) return NotFound();        
        var holdings = await _context.Holdings.Where(h => h.AccountId == account.Id).ToListAsync();
        var stocks = await _context.Stocks.ToListAsync();

        var holdingDtos = holdings.Select(h =>
        {
            var stock = stocks.First(s => s.Symbol == h.Symbol);
            return new HoldingDto(
                h.Symbol,
                h.Quantity,
                h.AverageCost,
                stock.Price,
                h.Quantity * stock.Price,
                (stock.Price - h.AverageCost) * h.Quantity
            );
        }).ToList();

        var totalValue = account.Cash + holdingDtos.Sum(h => h.MarketValue);
        return Ok(new PortfolioDto(account.Cash, holdingDtos, totalValue));

    }
    

}
