using Inventory.Application.Interfaces;
using Inventory.Application.Movements.Commands;
using Inventory.Domain.Entities;
using Mapster;
namespace Inventory.Application.Services;
public class MovementService : IMovementService
{
    private readonly IMovementCommandRepository _commandRepository;
    public MovementService(
        IMovementCommandRepository commandRepository)
    {
        _commandRepository = commandRepository;
    }
    public async Task<int> RegisterAsync(RegisterMovementCommand command)
    {
        var movement = command.Adapt<Movement>();
        return await _commandRepository.CreateAsync(movement);
    }
}