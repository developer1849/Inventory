using Inventory.Domain.Entities;
namespace Inventory.Application.Interfaces;
public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<int> CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
}