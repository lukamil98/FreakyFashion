using System.ComponentModel.DataAnnotations;

namespace FreakyFashion.Models.DTOs;

public class UpdateCategoryDto
{
    [Required]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Image { get; set; } = string.Empty;
}