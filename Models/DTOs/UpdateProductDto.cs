using System.ComponentModel.DataAnnotations;

namespace FreakyFashion.Models.DTOs;

public class UpdateProductDto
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
}