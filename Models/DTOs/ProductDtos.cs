using System.ComponentModel.DataAnnotations;

namespace FreakyFashion.Models.DTOs;

// Response DTOs
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Image { get; set; } = string.Empty;
    public string UrlSlug { get; set; } = string.Empty;
}

// Request DTOs
public class CreateProductDto
{
    [Required]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Required]
    public string Image { get; set; } = string.Empty;

    public List<int> Categories { get; set; } = new();
}
