using FreakyFashion.Data;
using FreakyFashion.Models.DTOs;
using FreakyFashion.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreakyFashion.Controllers;

[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    // GET /api/cart/{sessionId}
    [HttpGet("{sessionId}")]
    public async Task<ActionResult<IEnumerable<CartItemDto>>> GetCart(string sessionId)
    {
        var items = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.SessionId == sessionId)
            .Select(c => new CartItemDto
            {
                Id = c.Id,
                ProductId = c.ProductId,
                ProductName = c.Product.Name,
                Price = c.Product.Price,
                Quantity = c.Quantity
            })
            .ToListAsync();

        return Ok(items);
    }

    // POST /api/cart/{sessionId}
    [HttpPost("{sessionId}")]
    public async Task<IActionResult> AddToCart(string sessionId, [FromBody] AddToCartDto dto)
    {
        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product is null)
            return NotFound();

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.SessionId == sessionId && c.ProductId == dto.ProductId);

        if (existingItem is not null)
        {
            existingItem.Quantity += dto.Quantity;
        }
        else
        {
            _context.CartItems.Add(new CartItem
            {
                SessionId = sessionId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            });
        }

        await _context.SaveChangesAsync();
        return Ok();
    }

    // DELETE /api/cart/{sessionId}/{itemId}
    [HttpDelete("{sessionId}/{itemId}")]
    public async Task<IActionResult> RemoveFromCart(string sessionId, int itemId)
    {
        var item = await _context.CartItems
            .FirstOrDefaultAsync(c => c.Id == itemId && c.SessionId == sessionId);

        if (item is null)
            return NotFound();

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/cart/{sessionId}
    [HttpDelete("{sessionId}")]
    public async Task<IActionResult> ClearCart(string sessionId)
    {
        var items = await _context.CartItems
            .Where(c => c.SessionId == sessionId)
            .ToListAsync();

        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}