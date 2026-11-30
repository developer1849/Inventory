using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Dapper;
namespace Inventory.Infrastructure.Repositories;
public class ProductCommandRepository : IProductCommandRepository
{
    private readonly string _connectionString;
    public ProductCommandRepository(IConfiguration configuration)
    {
        _connectionString = configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "No se encontró la cadena de conexión 'DefaultConnection'.");
    }
    public async Task<int> CreateAsync(Product product)
    {
        const string sql = """
            INSERT INTO Products
                (Name, Price, Stock, CategoryId)
            OUTPUT INSERTED.Id
            VALUES
                (@Name, @Price, @Stock, @CategoryId);
            """;
        await using var connection = new SqlConnection(_connectionString);
        return await connection.QuerySingleAsync<int>(sql, product);
    }
    public async Task UpdateAsync(Product product)
    {
        const string sql = """
            UPDATE Products
            SET
                Name = @Name,
                Price = @Price,
                CategoryId = @CategoryId
            WHERE Id = @Id
                AND IsActive = 1;
            """;
        await using var connection = new SqlConnection(_connectionString);
        var affectedRows = await connection.ExecuteAsync(sql, product);
        if (affectedRows == 0)
            throw new KeyNotFoundException(
                $"No se encontró el producto con Id {product.Id}");
    }
    public async Task DeleteAsync(int id)
    {
        const string sql = """
        UPDATE Products
        SET IsActive = 0
        WHERE Id = @Id
          AND IsActive = 1;
        """;
        await using var connection = new SqlConnection(_connectionString);
        var affectedRows = await connection.ExecuteAsync(
            sql,
            new { Id = id });
        if (affectedRows == 0)
            throw new KeyNotFoundException(
                $"No se encontró el producto con Id {id} o ya está inactivo.");
    }
    public async Task ActivateAsync(int id)
    {
        const string sql = """
        UPDATE Products
        SET IsActive = 1
        WHERE Id = @Id
          AND IsActive = 0;
        """;
        await using var connection = new SqlConnection(_connectionString);
        var affectedRows = await connection.ExecuteAsync(
            sql, new { Id = id });
        if (affectedRows == 0)
            throw new KeyNotFoundException(
                $"No se encontró el producto con Id {id} o ya está activo.");
    }
}