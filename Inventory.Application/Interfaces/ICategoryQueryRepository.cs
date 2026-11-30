using Inventory.Domain.Entities;
namespace Inventory.Application.Interfaces;
public interface ICategoryQueryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
}