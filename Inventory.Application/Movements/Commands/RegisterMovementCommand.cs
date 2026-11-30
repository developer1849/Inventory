using Inventory.Domain.Enums;
namespace Inventory.Application.Movements.Commands;
public class RegisterMovementCommand
{
    public int Quantity { get; set; }
    public MovementType MovementType { get; set; }
    public int ProductId { get; set; }
}