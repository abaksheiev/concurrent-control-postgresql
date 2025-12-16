using CCP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CCP.DBContext;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = GetConnectionString(); 
        optionsBuilder.UseNpgsql(connectionString);

        // Optional logging to console
        optionsBuilder.EnableSensitiveDataLogging() // shows parameter values
            .LogTo(
                Console.WriteLine,
                new[]
                {
                    DbLoggerCategory.Database.Command.Name
                },
                LogLevel.Information);
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");


            entity.Property(p => p.Id).HasColumnName("id");
            entity.Property(p => p.Name).HasColumnName("name");
            entity.Property(p => p.Stock).HasColumnName("stock").HasDefaultValue(3);

            entity.Property<uint>("xmin")
                  .HasColumnName("xmin")
                  .HasColumnType("xid")
                  .IsConcurrencyToken()
                  .ValueGeneratedOnAddOrUpdate();
        });
    }
    private string GetConnectionString()
    {
        return "Host=localhost;Port=5432;Database=ccp;Username=postgres;Password=postgres";
    }
}

