using Inventory.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
namespace Inventory.Infrastructure.Persistence;
public partial class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }
    public virtual DbSet<Category> Categories { get; set; }
    public virtual DbSet<Movement> Movements { get; set; }
    public virtual DbSet<Product> Products { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);
        });
        modelBuilder.Entity<Movement>(entity =>
        {
            entity.Property(e => e.MovementDate).HasPrecision(0);
            entity.Property(e => e.MovementType)
                .HasMaxLength(3)
                .IsUnicode(false);
        });
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
        });
        ConfigureModel(modelBuilder);
        OnModelCreatingPartial(modelBuilder);
    }
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}