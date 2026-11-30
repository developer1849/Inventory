using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Mapster;
namespace Inventory.Infrastructure.Repositories;
public class ProductQueryRepository : IProductQueryRepository
{
    private readonly InventoryDbContext _context;
    public ProductQueryRepository(InventoryDbContext context)
    {
        _context = context;
    }
    public async Task<List<Product>> GetAllAsync()
    {
        var entities = await _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync();
        return entities.Adapt<List<Product>>();
    }
    public async Task<Product?> GetByIdAsync(int id)
    {
        var entity = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        return entity?.Adapt<Product>();
    }
    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Products
            .AnyAsync(p => p.Id == id && p.IsActive);
    }
}