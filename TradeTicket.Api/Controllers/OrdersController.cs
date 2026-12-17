using Microsoft.AspNetCore.Mvc;
using TradeTicket.Api.Models;
using TradeTicket.Api.Services;
using TradeTicket.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace TradeTicket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;
    private readonly AppDbContext _context;

    public OrdersController(OrderService orderService, AppDbContext context)
    {
        _orderService = orderService;
        _context = context;

    }

    [HttpPost]
    public async Task<ActionResult<Order>> PlaceOrder([FromBody] PlaceOrderRequest request, [FromHeader(Name = "Idempotency-Key")] string idempotencyKey)
    {

        try
        {
            var order = await _orderService.PlaceOrderAsync(request, idempotencyKey);
            return Created($"/api/orders/{order.Id}", order);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetOrders()
    {
        var orders = await _context.Orders.OrderByDescending(o => o.CreatedAt).ToListAsync();
        return Ok(orders);
    }
}
