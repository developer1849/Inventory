using Inventory.Domain.Entities;
namespace Inventory.Application.Interfaces;
public interface IProductQueryRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
}