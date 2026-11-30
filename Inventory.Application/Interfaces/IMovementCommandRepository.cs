using Inventory.Domain.Entities;
namespace Inventory.Application.Interfaces;
public interface IMovementCommandRepository
{
    Task<int> CreateAsync(Movement movement);
}