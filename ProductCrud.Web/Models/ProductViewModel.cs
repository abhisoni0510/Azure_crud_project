// Import DataAnnotations for form validation and display formatting in Razor views.
using System.ComponentModel.DataAnnotations;

// Define the Models namespace inside ProductCrud.Web.
namespace ProductCrud.Web.Models
{
    // ViewModel used by MVC Razor views to display products and submit Create/Edit forms with an image file.
    public class ProductViewModel
    {
        // Product ID returned from the API (0 when creating a new product).
        public int Id { get; set; }

        // Marks Name as required on both client-side and server-side MVC validation.
        [Required(ErrorMessage = "Product name is required.")]
        // Limits Name length to 150 characters to match the API and SQL column.
        [MaxLength(150)]
        // Stores the product name.
        public string Name { get; set; } = string.Empty;

        // Marks Category as required in the MVC form.
        [Required(ErrorMessage = "Category is required.")]
        // Limits Category length to 100 characters to match the API and SQL column.
        [MaxLength(100)]
        // Stores the product category.
        public string Category { get; set; } = string.Empty;

        // Validates that Price is greater than zero.
        [Range(0.01, 9999999.99, ErrorMessage = "Price must be greater than 0.")]
        // Stores the product price.
        public decimal Price { get; set; }

        // Stores the existing Azure Blob Storage image URL returned from the API.
        public string? ImageUrl { get; set; }

        // Stores the UTC creation timestamp returned from the API.
        public DateTime CreatedAt { get; set; }

        // Holds the file selected in the HTML <input type="file"> on Create and Edit pages.
        [Display(Name = "Product Image")]
        public IFormFile? ImageFile { get; set; }
    }
}
