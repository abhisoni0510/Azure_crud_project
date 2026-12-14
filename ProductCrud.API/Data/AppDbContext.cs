// Import Entity Framework Core base classes and DbSet<T>.
using Microsoft.EntityFrameworkCore;
// Import our Product model class.
using ProductCrud.API.Models;

// Define the Data namespace for database context classes.
namespace ProductCrud.API.Data;

// AppDbContext bridges our C# Product entities with the Azure SQL Database.
public class AppDbContext : DbContext
{
    // Constructor receives DbContextOptions (including the SQL connection string) via Dependency Injection.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Exposes the Products table in Azure SQL so we can query, insert, update, and delete Product rows.
    public DbSet<Product> Products => Set<Product>();
}
