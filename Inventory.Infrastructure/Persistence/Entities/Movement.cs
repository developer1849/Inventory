namespace Inventory.Infrastructure.Persistence.Entities;
public partial class Movement
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public string MovementType { get; set; } = null!;
    public DateTime MovementDate { get; set; }
    public int ProductId { get; set; }
}