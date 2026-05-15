using Microsoft.EntityFrameworkCore;

using AirTaskerClone_API.Models;

namespace AirTaskerClone_API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // EF Core tracked entities
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Category");

            entity.HasKey(c => c.CategoryId);

            entity.Property(c => c.CategoryName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(c => c.Description)
                .HasMaxLength(500);

            entity.Property(c => c.CreatedDate)
                .IsRequired();

            entity.Property(c => c.CreatedBy)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(c => c.ModifiedBy)
                .HasMaxLength(100);
        });
    }
}