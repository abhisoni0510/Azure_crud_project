// Import DataAnnotations namespace for validation attributes like [Required] and [MaxLength].
using System.ComponentModel.DataAnnotations;
// Import Schema namespace for database column mapping attributes like [Column].
using System.ComponentModel.DataAnnotations.Schema;

// Define the Models namespace inside the ProductCrud.API project.
namespace ProductCrud.API.Models
{
    // Represents a Product entity that maps directly to the dbo.Products table in Azure SQL.
    public class Product
    {
        // Primary key column (auto-incremented integer by SQL Server).
        public int Id { get; set; }

        // Marks Name as required (NOT NULL in SQL and validated in API requests).
        [Required]
        // Restricts Name length to 150 characters in SQL Server (nvarchar(150)).
        [MaxLength(150)]
        // Stores the product name; initialized to empty string to satisfy C# non-nullable rules.
        public string Name { get; set; } = string.Empty;

        // Restricts Category length to 100 characters in SQL Server (nvarchar(100)).
        [MaxLength(100)]
        // Stores the product category; initialized to empty string to avoid null reference warnings.
        public string Category { get; set; } = string.Empty;

        // Explicitly sets SQL column type to decimal(18,2) so currency values are stored without rounding issues.
        [Column(TypeName = "decimal(18,2)")]
        // Stores the product price.
        public decimal Price { get; set; }

        // Stores the public Azure Blob Storage URL of the product image (nullable if no image is uploaded).
        public string? ImageUrl { get; set; }

        // Stores the UTC timestamp when the product was created; defaults to current UTC time.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
