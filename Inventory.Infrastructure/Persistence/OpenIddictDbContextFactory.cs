using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace Inventory.Infrastructure.Persistence;
public class OpenIddictDbContextFactory
    : IDesignTimeDbContextFactory<OpenIddictDbContext>
{
    public OpenIddictDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<OpenIddictDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=Inventory;Trusted_Connection=True;TrustServerCertificate=True;",
            options =>
            {
                options.MigrationsAssembly(
                    typeof(OpenIddictDbContext).Assembly.FullName);
            });
        optionsBuilder.UseOpenIddict();
        return new OpenIddictDbContext(optionsBuilder.Options);
    }
}