namespace FreakyFashion.Models.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string UrlSlug { get; set; } = string.Empty;

    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
}
