// Import DataAnnotations namespace for request validation attributes.
using System.ComponentModel.DataAnnotations;

// Define the DTOs namespace for Data Transfer Objects used in API endpoints.
namespace ProductCrud.API.DTOs
{
    // DTO used by POST and PUT endpoints to accept form fields plus an optional uploaded image file.
    public class ProductCreateUpdateDto
    {
        // Ensures the product name is provided in the multipart/form-data request.
        [Required]
        // Limits the incoming product name to 150 characters.
        [MaxLength(150)]
        // Product name sent from the form.
        public string Name { get; set; } = string.Empty;

        // Limits the incoming category name to 100 characters.
        [MaxLength(100)]
        // Product category sent from the form.
        public string Category { get; set; } = string.Empty;

        // Ensures the product price is a positive value.
        [Range(0.01, 9999999.99)]
        // Product price sent from the form.
        public decimal Price { get; set; }

        // Optional uploaded image file from the form (nullable so Create/Update works even without a new image).
        public IFormFile? Image { get; set; }
    }
}
