using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Mapster;
namespace Inventory.Infrastructure.Repositories;
public class CategoryQueryRepository : ICategoryQueryRepository
{
    private readonly InventoryDbContext _context;
    public CategoryQueryRepository(InventoryDbContext context)
    {
        _context = context;
    }
    public async Task<List<Category>> GetAllAsync()
    {
        var entities = await _context.Categories
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync();
        return entities.Adapt<List<Category>>();
    }
    public async Task<Category?> GetByIdAsync(int id)
    {
        var entity = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        return entity?.Adapt<Category>();
    }
    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Categories
            .AnyAsync(c => c.Id == id && c.IsActive);
    }
}