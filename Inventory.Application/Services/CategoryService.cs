using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
namespace Inventory.Application.Services;
public class CategoryService : ICategoryService
{
    private readonly ICategoryQueryRepository _queryRepository;
    private readonly ICategoryCommandRepository _commandRepository;
    public CategoryService(
        ICategoryQueryRepository queryRepository,
        ICategoryCommandRepository commandRepository)
    {
        _queryRepository = queryRepository;
        _commandRepository = commandRepository;
    }
    public async Task<List<Category>> GetAllAsync()
    {
        return await _queryRepository.GetAllAsync();
    }
    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _queryRepository.GetByIdAsync(id);
    }
    public async Task<int> CreateAsync(Category category)
    {
        return await _commandRepository.CreateAsync(category);
    }
    public async Task UpdateAsync(Category category)
    {
        await _commandRepository.UpdateAsync(category);
    }
    public async Task DeleteAsync(int id)
    {
        await _commandRepository.DeleteAsync(id);
    }
    public async Task ActivateAsync(int id)
    {
        await _commandRepository.ActivateAsync(id);
    }
}