using Microsoft.EntityFrameworkCore;
namespace Inventory.Infrastructure.Persistence;
public class OpenIddictDbContext : DbContext
{
    public OpenIddictDbContext(
        DbContextOptions<OpenIddictDbContext> options)
        : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.UseOpenIddict();
    }
}