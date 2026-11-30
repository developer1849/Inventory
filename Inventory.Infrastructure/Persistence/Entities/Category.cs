namespace Inventory.Infrastructure.Persistence.Entities;
public partial class Category
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool IsActive { get; set; }
}