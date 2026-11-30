using Inventory.Application.Movements.Commands;
namespace Inventory.Application.Interfaces;
public interface IMovementService
{
    Task<int> RegisterAsync(RegisterMovementCommand movement);
}