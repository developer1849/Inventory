using Inventory.Domain.Entities;
namespace Inventory.Application.Interfaces;
public interface IProductCommandRepository
{
    Task<int> CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
}