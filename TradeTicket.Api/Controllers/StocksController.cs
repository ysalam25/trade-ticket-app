using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeTicket.Api.Data;
using TradeTicket.Api.Models;

namespace TradeTicket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StocksController : ControllerBase
{
    private readonly AppDbContext _context;

    public StocksController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Stock>>> GetStocks()
    {
        var stocks = await _context.Stocks.ToListAsync();
        return Ok(stocks);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Stock>> GetStock(int id)
    {
        var stock = await _context.Stocks.FindAsync(id);
        if(stock == null)
        {
            return NotFound();
        }
        return Ok(stock);
    }
    

}