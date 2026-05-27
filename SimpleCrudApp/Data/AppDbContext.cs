using Microsoft.EntityFrameworkCore;
using SimpleCrudApp.Domain;

namespace SimpleCrudApp.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var product = modelBuilder.Entity<Product>();
        product.ToTable("Products");
        product.HasKey(x => x.Id);
        product.Property(x => x.Name).HasMaxLength(200).IsRequired();
        product.Property(x => x.Description).HasMaxLength(2000);
        product.Property(x => x.Category).HasMaxLength(100).IsRequired();
        product.Property(x => x.Price).HasPrecision(18, 2);
        product.Property(x => x.RowVersion).IsRowVersion();
    }
}
