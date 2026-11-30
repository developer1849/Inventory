using Dapper;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ConcurrencyException = Inventory.Application.Exceptions.ConcurrencyException;
namespace Inventory.Infrastructure.Repositories;
public class MovementCommandRepository : IMovementCommandRepository
{
    private readonly string _connectionString;
    public MovementCommandRepository(IConfiguration configuration)
    {
        _connectionString = configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "No se encontró la cadena de conexión 'DefaultConnection'.");
    }
    public async Task<int> CreateAsync(Movement movement)
    {
        if (movement.Quantity <= 0)
            throw new InvalidOperationException(
                "La cantidad del movimiento debe ser mayor que cero.");
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction =
            await connection.BeginTransactionAsync();
        try
        {
            const string selectSql = """
                SELECT Stock, RowVersion
                FROM Products
                WHERE Id = @ProductId;
                """;
            var product = await connection.QuerySingleOrDefaultAsync<ProductStock>(
                selectSql,
                new { movement.ProductId },
                transaction);
            if (product is null)
                throw new InvalidOperationException("Producto no encontrado.");
            var newStock = movement.MovementType switch
            {
                MovementType.IN => product.Stock + movement.Quantity,
                MovementType.OUT when product.Stock >= movement.Quantity
                    => product.Stock - movement.Quantity,
                MovementType.OUT
                    => throw new InvalidOperationException(
                        "Stock insuficiente."),
                  _ => throw new InvalidOperationException(
                    "Tipo de movimiento inválido.")
            };
            const string updateSql = """
                UPDATE Products
                SET Stock = @NewStock
                WHERE Id = @ProductId
                  AND RowVersion = @RowVersion;
                """;
            var affectedRows = await connection.ExecuteAsync(
                updateSql,
                new
                {
                    NewStock = newStock,
                    movement.ProductId,
                    product.RowVersion
                },
                transaction);
            if (affectedRows == 0)
                throw new ConcurrencyException(
                    "El stock del producto fue modificado por otra operación.");
            const string insertSql = """
                INSERT INTO Movements
                    (Quantity, MovementType, MovementDate, ProductId)
                OUTPUT INSERTED.Id
                VALUES
                    (@Quantity, @MovementType, @MovementDate, @ProductId);
                """;
            var movementDate = movement.MovementDate == default
                ? DateTime.UtcNow
                : movement.MovementDate;
            var movementId = await connection.QuerySingleAsync<int>(
                insertSql,
                new
                {
                    movement.Quantity,
                    MovementType = movement.MovementType.ToString(),
                    MovementDate = movementDate,
                    movement.ProductId
                },
                transaction);
            await transaction.CommitAsync();
            return movementId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
    private sealed class ProductStock
    {
        public int Stock { get; set; }
        public byte[] RowVersion { get; set; } = [];
    }
}