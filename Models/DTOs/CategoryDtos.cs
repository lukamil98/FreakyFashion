using System.ComponentModel.DataAnnotations;

namespace FreakyFashion.Models.DTOs;

// Response DTOs
public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string UrlSlug { get; set; } = string.Empty;
    public List<ProductDto> Products { get; set; } = new();
}

public class CategorySummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
}

// Request DTOs
public class CreateCategoryDto
{
    [Required]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Image { get; set; } = string.Empty;
}
