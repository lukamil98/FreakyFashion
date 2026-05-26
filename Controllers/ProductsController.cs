using FreakyFashion.Data;
using FreakyFashion.Models.DTOs;
using FreakyFashion.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreakyFashion.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // GET /api/products
    // GET /api/products?slug={slug}
    // GET /api/products?page=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
        [FromQuery] string? slug,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (slug is not null)
        {
            var filtered = await _context.Products
                .Where(p => p.UrlSlug == slug)
                .Select(p => MapToDto(p))
                .ToListAsync();

            return Ok(filtered);
        }

        var products = await _context.Products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => MapToDto(p))
            .ToListAsync();

        return Ok(products);
    }

    // GET /api/products/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
            return NotFound();

        return Ok(MapToDto(product));
    }

    // POST /api/products
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Image = dto.Image,
            UrlSlug = GenerateSlug(dto.Name)
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        foreach (var categoryId in dto.Categories)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == categoryId);
            if (categoryExists)
            {
                _context.ProductCategories.Add(new ProductCategory
                {
                    ProductId = product.Id,
                    CategoryId = categoryId
                });
            }
        }

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, MapToDto(product));
    }

    // PATCH /api/products/{id}
    [HttpPatch("{id}")]
    [Authorize]
    public async Task<ActionResult<ProductDto>> PatchProduct(
        int id,
        [FromBody] JsonPatchDocument<UpdateProductDto> patchDoc)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
            return NotFound();

        var dto = new UpdateProductDto
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Image = product.Image
        };

        patchDoc.ApplyTo(dto, ModelState);

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Image = dto.Image;
        product.UrlSlug = GenerateSlug(dto.Name);

        await _context.SaveChangesAsync();

        return Ok(MapToDto(product));
    }

    // DELETE /api/products/{id}
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
            return NotFound();

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static ProductDto MapToDto(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        Image = p.Image,
        UrlSlug = p.UrlSlug
    };

    private static string GenerateSlug(string name)
    {
        return name.ToLower()
            .Replace(" ", "-")
            .Replace("å", "a")
            .Replace("ä", "a")
            .Replace("ö", "o");
    }
}