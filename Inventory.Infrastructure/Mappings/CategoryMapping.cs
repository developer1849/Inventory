using Mapster;
using Inventory.Domain.Entities;
using PersistenceCategory = Inventory.Infrastructure.Persistence.Entities.Category;
namespace Inventory.Infrastructure.Mappings;
public static class CategoryMapping
{
    public static void Register()
    {
        TypeAdapterConfig<PersistenceCategory, Category>
            .NewConfig();
        TypeAdapterConfig<Category, PersistenceCategory>
            .NewConfig();
    }
}