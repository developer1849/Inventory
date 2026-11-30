using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
namespace Inventory.Application.Services;
public class ProductService : IProductService
{
    private readonly IProductQueryRepository _queryRepository;
    private readonly IProductCommandRepository _commandRepository;
    public ProductService(
        IProductQueryRepository queryRepository,
        IProductCommandRepository commandRepository)
    {
        _queryRepository = queryRepository;
        _commandRepository = commandRepository;
    }
    public async Task<List<Product>> GetAllAsync()
    {
        return await _queryRepository.GetAllAsync();
    }
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _queryRepository.GetByIdAsync(id);
    }
    public async Task<int> CreateAsync(Product product)
    {
        return await _commandRepository.CreateAsync(product);
    }
    public async Task UpdateAsync(Product product)
    {
        await _commandRepository.UpdateAsync(product);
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