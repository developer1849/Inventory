namespace Inventory.Infrastructure.Persistence.Entities;
public partial class Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
    public int? CategoryId { get; set; }
    public bool IsActive { get; set; }
    public byte[] RowVersion { get; set; } = [];
}