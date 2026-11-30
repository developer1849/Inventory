using Inventory.Domain.Entities;
namespace Inventory.Application.Interfaces;
public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<int> CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
}