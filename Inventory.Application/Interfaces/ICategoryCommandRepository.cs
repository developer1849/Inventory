using Inventory.Domain.Entities;
namespace Inventory.Application.Interfaces;
public interface ICategoryCommandRepository
{
    Task<int> CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
}