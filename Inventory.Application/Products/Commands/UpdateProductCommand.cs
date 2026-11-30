namespace Inventory.Application.Products.Commands;
public class UpdateProductCommand
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
}