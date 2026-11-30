using Inventory.Domain.Enums;
namespace Inventory.Domain.Entities;
public class Movement
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public MovementType MovementType { get; set; }
    public DateTime MovementDate { get; set; }
    public Product? Product { get; set; }
    public int ProductId { get; set; }
}