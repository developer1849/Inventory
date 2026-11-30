using Mapster;
using Inventory.Domain.Entities;
using PersistenceProduct = Inventory.Infrastructure.Persistence.Entities.Product;
namespace Inventory.Infrastructure.Mappings;
public static class ProductMapping
{
    public static void Register()
    {
        TypeAdapterConfig<PersistenceProduct, Product>
            .NewConfig();
        TypeAdapterConfig<Product, PersistenceProduct>
            .NewConfig();
    }
}