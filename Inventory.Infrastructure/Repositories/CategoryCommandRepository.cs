using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Dapper;
namespace Inventory.Infrastructure.Repositories;
public class CategoryCommandRepository : ICategoryCommandRepository
{
    private readonly string _connectionString;
    public CategoryCommandRepository(IConfiguration configuration)
    {
        _connectionString = configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' not found.");
    }
    public async Task<int> CreateAsync(Category category)
    {
        const string sql = """
            INSERT INTO Categories
                (Name)
            OUTPUT INSERTED.Id
            VALUES
                (@Name);
            """;
        await using var connection = new SqlConnection(_connectionString);
        return await connection.QuerySingleAsync<int>(sql, category);
    }
    public async Task UpdateAsync(Category category)
    {
        const string sql = """
            UPDATE Categories
            SET
                Name = @Name
            WHERE Id = @Id
                AND IsActive = 1;
            """;
        await using var connection = new SqlConnection(_connectionString);
        var affectedRows = await connection.ExecuteAsync(sql, category);
        if (affectedRows == 0)
            throw new KeyNotFoundException(
                $"Category with ID {category.Id} was not found.");
    }
    public async Task DeleteAsync(int id)
    {
        const string sql = """
        UPDATE Categories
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
                $"Category with ID {id} was not found or is already inactive.");
    }
    public async Task ActivateAsync(int id)
    {
        const string sql = """
        UPDATE Categories
        SET IsActive = 1
        WHERE Id = @Id
          AND IsActive = 0;
        """;
        await using var connection = new SqlConnection(_connectionString);
        var affectedRows = await connection.ExecuteAsync(
            sql, new { Id = id });
        if (affectedRows == 0)
            throw new KeyNotFoundException(
                $"Category with ID {id} was not found or is already active.");
    }
}