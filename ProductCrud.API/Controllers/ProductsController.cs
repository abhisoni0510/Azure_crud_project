// Import ASP.NET Core MVC attributes and ActionResult types.
using Microsoft.AspNetCore.Mvc;
// Import Entity Framework Core async query extensions like ToListAsync().
using Microsoft.EntityFrameworkCore;
// Import our AppDbContext for Azure SQL access.
using ProductCrud.API.Data;
// Import our DTO for handling multipart form uploads.
using ProductCrud.API.DTOs;
// Import our Product entity model.
using ProductCrud.API.Models;
// Import our IBlobService for Azure Blob Storage operations.
using ProductCrud.API.Services;

// Define the Controllers namespace inside ProductCrud.API.
namespace ProductCrud.API.Controllers
{
    // Sets the base URL route for this controller to "api/products".
    [Route("api/[controller]")]
    // Enables automatic model validation and API-specific behaviors.
    [ApiController]
    // Handles all CRUD HTTP requests for Products (Azure SQL + Azure Blob Storage).
    public class ProductsController : ControllerBase
    {
        // Holds the injected Entity Framework database context.
        private readonly AppDbContext _context;

        // Holds the injected Azure Blob Storage service.
        private readonly IBlobService _blobService;

        // Constructor injects AppDbContext and IBlobService via Dependency Injection.
        public ProductsController(AppDbContext context, IBlobService blobService)
        {
            // Assign the database context to the private field.
            _context = context;
            // Assign the blob service to the private field.
            _blobService = blobService;
        }

        // Handles GET api/products to return all products.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            // Query all products from Azure SQL ordered by newest first without tracking overhead.
            var products = await _context.Products
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            // Return HTTP 200 OK with the JSON list of products.
            return Ok(products);
        }

        // Handles GET api/products/{id} to return a single product by ID.
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            // Search for the product in Azure SQL by primary key.
            var product = await _context.Products.FindAsync(id);

            // If no product exists with that ID, return HTTP 404 Not Found.
            if (product is null)
            {
                return NotFound();
            }

            // Return HTTP 200 OK with the found product.
            return Ok(product);
        }

        // Handles POST api/products with multipart/form-data (text fields + optional image file).
        [HttpPost]
        public async Task<ActionResult<Product>> Create([FromForm] ProductCreateUpdateDto dto)
        {
            // Initialize imageUrl as null in case no image was uploaded.
            string? imageUrl = null;

            // Check if the user attached a non-empty image file.
            if (dto.Image is not null && dto.Image.Length > 0)
            {
                // Upload the image to Azure Blob Storage and capture its public URL.
                imageUrl = await _blobService.UploadAsync(dto.Image);
            }

            // Create a new Product entity populated from the incoming DTO and Blob URL.
            var product = new Product
            {
                // Copy the product name.
                Name = dto.Name,
                // Copy the product category.
                Category = dto.Category,
                // Copy the product price.
                Price = dto.Price,
                // Store the uploaded Blob URL (or null).
                ImageUrl = imageUrl,
                // Set creation timestamp in UTC.
                CreatedAt = DateTime.UtcNow
            };

            // Stage the new product for insertion into Azure SQL.
            _context.Products.Add(product);

            // Execute the INSERT statement against Azure SQL and populate product.Id.
            await _context.SaveChangesAsync();

            // Return HTTP 201 Created with a Location header pointing to GetById and the created product body.
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // Handles PUT api/products/{id} with multipart/form-data to update an existing product.
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Product>> Update(int id, [FromForm] ProductCreateUpdateDto dto)
        {
            // Find the existing product row in Azure SQL by ID.
            var product = await _context.Products.FindAsync(id);

            // If the product does not exist, return HTTP 404 Not Found.
            if (product is null)
            {
                return NotFound();
            }

            // Check if a replacement image file was uploaded in this request.
            if (dto.Image is not null && dto.Image.Length > 0)
            {
                // If the product already has an old image in Blob Storage, delete it first to avoid orphan files.
                if (!string.IsNullOrWhiteSpace(product.ImageUrl))
                {
                    await _blobService.DeleteAsync(product.ImageUrl);
                }

                // Upload the new image to Blob Storage and update ImageUrl.
                product.ImageUrl = await _blobService.UploadAsync(dto.Image);
            }

            // Update the product's Name from the form DTO.
            product.Name = dto.Name;
            // Update the product's Category from the form DTO.
            product.Category = dto.Category;
            // Update the product's Price from the form DTO.
            product.Price = dto.Price;

            // Save all updated fields back to Azure SQL.
            await _context.SaveChangesAsync();

            // Return HTTP 200 OK with the updated product JSON.
            return Ok(product);
        }

        // Handles DELETE api/products/{id} to remove both the Blob image and the Azure SQL row.
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Find the existing product row in Azure SQL by ID.
            var product = await _context.Products.FindAsync(id);

            // If the product does not exist, return HTTP 404 Not Found.
            if (product is null)
            {
                return NotFound();
            }

            // If the product has an image stored in Azure Blob Storage, delete it first.
            if (!string.IsNullOrWhiteSpace(product.ImageUrl))
            {
                await _blobService.DeleteAsync(product.ImageUrl);
            }

            // Mark the product entity for deletion in Entity Framework.
            _context.Products.Remove(product);

            // Execute the DELETE statement against Azure SQL.
            await _context.SaveChangesAsync();

            // Return HTTP 204 No Content to indicate successful deletion.
            return NoContent();
        }
    }
}
