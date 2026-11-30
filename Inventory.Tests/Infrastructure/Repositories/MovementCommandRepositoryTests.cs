using Inventory.Domain.Entities;
using Inventory.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
namespace Inventory.Tests.Infrastructure.Repositories;
public class MovementCommandRepositoryTests
{
    private readonly IConfiguration _configuration;
    public MovementCommandRepositoryTests()
    {
        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "FakeConnection"
            })
            .Build();
    }
    [Fact(DisplayName = "Invalid connection string")]
    [Trait("Feature", "Movement")]
    public async Task CreateAsync_InvalidConnectionString_ShouldThrowException()
    {
        var repository = new MovementCommandRepository(_configuration);
        var movement = new Movement
        {
            ProductId = 1,
            Quantity = 5
        };
        await Assert.ThrowsAsync<ArgumentException>(
            () => repository.CreateAsync(movement)
        );
    }
    [Fact(DisplayName = "Invalid movement quantity - Zero")]
    [Trait("Feature", "Movement")]
    public async Task CreateAsync_ZeroQuantity_ShouldThrowException()
    {
        var repository = new MovementCommandRepository(_configuration);
        var movement = new Movement
        {
            ProductId = 1,
            Quantity = 0
        };
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => repository.CreateAsync(movement)
        );
        Assert.Equal(
            "La cantidad del movimiento debe ser mayor que cero.",
            exception.Message
        );
    }
    [Theory(DisplayName = "Invalid movement quantity - Negative")]
    [InlineData(-5)]
    [Trait("Feature", "Movement")]
    public async Task CreateAsync_NegativeQuantity_ShouldThrowException(
        int quantity)
    {
        var repository = new MovementCommandRepository(_configuration);
        var movement = new Movement
        {
            ProductId = 1,
            Quantity = quantity
        };
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => repository.CreateAsync(movement)
        );
        Assert.Equal(
            "La cantidad del movimiento debe ser mayor que cero.",
            exception.Message
        );
    }
}