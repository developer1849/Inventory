using Microsoft.EntityFrameworkCore;
namespace Inventory.Infrastructure.Persistence;
public partial class InventoryDbContext
{
    private static void ConfigureModel(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(InventoryDbContext).Assembly);
    }
}