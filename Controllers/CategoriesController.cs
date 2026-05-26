using FreakyFashion.Data;
using FreakyFashion.Models.DTOs;
using FreakyFashion.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreakyFashion.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    // GET /api/categories
    // GET /api/categories?slug={slug}
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories([FromQuery] string? slug)
    {
        var query = _context.Categories
            .Include(c => c.ProductCategories)
                .ThenInclude(pc => pc.Product)
            .AsQueryable();

        if (slug is not null)
        {
            var filtered = await query
                .Where(c => c.UrlSlug == slug)
                .Select(c => MapToDto(c))
                .ToListAsync();

            return Ok(filtered);
        }

        var categories = await query
            .Select(c => MapToDto(c))
            .ToListAsync();

        return Ok(categories);
    }

    // GET /api/categories/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDto>> GetCategory(int id)
    {
        var category = await _context.Categories
            .Include(c => c.ProductCategories)
                .ThenInclude(pc => pc.Product)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return NotFound();

        return Ok(MapToDto(category));
    }

    // POST /api/categories
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<CategorySummaryDto>> CreateCategory([FromBody] CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Image = dto.Image,
            UrlSlug = GenerateSlug(dto.Name)
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var result = new CategorySummaryDto
        {
            Id = category.Id,
            Name = category.Name,
            Image = category.Image
        };

        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, result);
    }

    // PATCH /api/categories/{id}
    [HttpPatch("{id}")]
    [Authorize]
    public async Task<IActionResult> PatchCategory(
        int id,
        [FromBody] JsonPatchDocument<UpdateCategoryDto> patchDoc)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category is null)
            return NotFound();

        var dto = new UpdateCategoryDto
        {
            Name = category.Name,
            Image = category.Image
        };

        patchDoc.ApplyTo(dto, ModelState);

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        category.Name = dto.Name;
        category.Image = dto.Image;
        category.UrlSlug = GenerateSlug(dto.Name);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE /api/categories/{id}
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category is null)
            return NotFound();

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE /api/categories/{categoryId}/products/{productId}
    [HttpDelete("{categoryId}/products/{productId}")]
    [Authorize]
    public async Task<IActionResult> RemoveProductFromCategory(int categoryId, int productId)
    {
        var productCategory = await _context.ProductCategories
            .FirstOrDefaultAsync(pc => pc.CategoryId == categoryId && pc.ProductId == productId);

        if (productCategory is null)
            return NotFound();

        _context.ProductCategories.Remove(productCategory);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static CategoryDto MapToDto(Category c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Image = c.Image,
        UrlSlug = c.UrlSlug,
        Products = c.ProductCategories.Select(pc => new ProductDto
        {
            Id = pc.Product.Id,
            Name = pc.Product.Name,
            Description = pc.Product.Description,
            Price = pc.Product.Price,
            Image = pc.Product.Image,
            UrlSlug = pc.Product.UrlSlug
        }).ToList()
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