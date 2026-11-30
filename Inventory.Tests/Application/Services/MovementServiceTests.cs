using Inventory.Application.Exceptions;
using Inventory.Application.Interfaces;
using Inventory.Application.Movements.Commands;
using Inventory.Application.Services;
using Inventory.Domain.Entities;
using Moq;
namespace Inventory.Tests.Application.Services;
public class MovementServiceTests
{
    private readonly Mock<IMovementCommandRepository> _commandRepository;
    private readonly MovementService _movementService;
    public MovementServiceTests()
    {
        _commandRepository = new Mock<IMovementCommandRepository>();
        _movementService = new MovementService(
            _commandRepository.Object
        );
    }
    [Fact(DisplayName = "Successful movement registration")]
    [Trait("Feature", "Movement")]
    public async Task RegisterAsync_ValidCommand_ShouldReturnMovementId()
    {
        var command = new RegisterMovementCommand
        {
            ProductId = 1,
            Quantity = 5
        };
        _commandRepository
            .Setup(x => x.CreateAsync(It.IsAny<Movement>()))
            .ReturnsAsync(10);
        var result = await _movementService.RegisterAsync(command);
        Assert.Equal(10, result);
        _commandRepository.Verify(
            x => x.CreateAsync(It.Is<Movement>(m =>
                m.ProductId == command.ProductId &&
                m.Quantity == command.Quantity)),
            Times.Once
        );
    }
    [Fact(DisplayName = "Movement concurrency conflict")]
    [Trait("Feature", "Concurrency")]
    public async Task RegisterAsync_ConcurrencyConflict_ShouldThrowException()
    {
        var command = new RegisterMovementCommand
        {
            ProductId = 1,
            Quantity = 5
        };
        _commandRepository
            .Setup(x => x.CreateAsync(It.IsAny<Movement>()))
            .ThrowsAsync(
                new ConcurrencyException(
                    "El stock del producto fue modificado por otra operación."
                )
            );
        var exception = await Assert.ThrowsAsync<ConcurrencyException>(
            () => _movementService.RegisterAsync(command)
        );
        Assert.Equal(
            "El stock del producto fue modificado por otra operación.",
            exception.Message
        );
        _commandRepository.Verify(
            x => x.CreateAsync(It.IsAny<Movement>()),
            Times.Once
        );
    }
}