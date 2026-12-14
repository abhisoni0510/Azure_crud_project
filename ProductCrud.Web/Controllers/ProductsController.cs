// Import System.Net.Http.Headers to set Content-Type headers on uploaded file streams.
using System.Net.Http.Headers;
// Import System.Net.Http.Json for GetFromJsonAsync helper methods.
using System.Net.Http.Json;
// Import ASP.NET Core MVC controller base classes and action results.
using Microsoft.AspNetCore.Mvc;
// Import our ProductViewModel class.
using ProductCrud.Web.Models;

// Define the Controllers namespace inside ProductCrud.Web.
namespace ProductCrud.Web.Controllers
{
    // MVC Controller that renders Razor views and calls ProductCrud.API over HttpClient.
    public class ProductsController : Controller
    {
        // Holds the factory used to create our pre-configured "ProductApi" HttpClient.
        private readonly IHttpClientFactory _httpClientFactory;

        // Constructor injects IHttpClientFactory via Dependency Injection.
        public ProductsController(IHttpClientFactory httpClientFactory)
        {
            // Store the injected factory in the private field.
            _httpClientFactory = httpClientFactory;
        }

        // Helper method that builds MultipartFormDataContent (text fields + optional file stream) for Create and Edit.
        private static MultipartFormDataContent BuildMultipartContent(ProductViewModel model)
        {
            // Create a multipart/form-data container matching the API's [FromForm] DTO.
            var form = new MultipartFormDataContent();

            // Add the product Name field to the form payload.
            form.Add(new StringContent(model.Name), nameof(model.Name));

            // Add the product Category field to the form payload.
            form.Add(new StringContent(model.Category), nameof(model.Category));

            // Add the product Price field formatted as invariant decimal string.
            form.Add(new StringContent(model.Price.ToString(System.Globalization.CultureInfo.InvariantCulture)), nameof(model.Price));

            // Check if the user selected an image file in the browser form.
            if (model.ImageFile is not null && model.ImageFile.Length > 0)
            {
                // Wrap the uploaded file's read stream inside StreamContent for HTTP transmission.
                var fileContent = new StreamContent(model.ImageFile.OpenReadStream());

                // Set the file's Content-Type header (e.g., "image/png") so the API BlobService knows the MIME type.
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(model.ImageFile.ContentType);

                // Add the file under the field name "Image" to match ProductCreateUpdateDto.Image on the API.
                form.Add(fileContent, "Image", model.ImageFile.FileName);
            }

            // Return the completed multipart payload ready to POST or PUT.
            return form;
        }

        // Handles GET /Products to display the list of all products.
        public async Task<IActionResult> Index()
        {
            // Create an HttpClient configured with the ProductCrud.API BaseAddress.
            var client = _httpClientFactory.CreateClient("ProductApi");

            // Call GET api/products and deserialize the JSON array into List<ProductViewModel>.
            var products = await client.GetFromJsonAsync<List<ProductViewModel>>("api/products") ?? new List<ProductViewModel>();

            // Pass the product list to the Views/Products/Index.cshtml view.
            return View(products);
        }

        // Handles GET /Products/Create to show the empty Create Product form.
        public IActionResult Create()
        {
            // Render Views/Products/Create.cshtml with an empty ViewModel.
            return View(new ProductViewModel());
        }

        // Handles POST /Products/Create when the user submits the Create form.
        [HttpPost]
        // Protects against Cross-Site Request Forgery (CSRF) attacks.
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            // If form validation failed (e.g., missing Name or invalid Price), re-display the form with errors.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Create an HttpClient for calling ProductCrud.API.
            var client = _httpClientFactory.CreateClient("ProductApi");

            // Build the multipart/form-data payload including text fields and optional image stream.
            using var form = BuildMultipartContent(model);

            // Send POST api/products to the API.
            var response = await client.PostAsync("api/products", form);

            // If the API returned 2xx (201 Created), redirect back to the product list.
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            // Otherwise, show an error message on the form so the user knows the API call failed.
            ModelState.AddModelError(string.Empty, $"API error while creating product (Status: {(int)response.StatusCode}).");
            return View(model);
        }

        // Handles GET /Products/Edit/{id} to load the existing product into the Edit form.
        public async Task<IActionResult> Edit(int id)
        {
            // Create an HttpClient for calling ProductCrud.API.
            var client = _httpClientFactory.CreateClient("ProductApi");

            // Fetch the existing product from GET api/products/{id}.
            var product = await client.GetFromJsonAsync<ProductViewModel>($"api/products/{id}");

            // If the product was not found, return HTTP 404.
            if (product is null)
            {
                return NotFound();
            }

            // Render Views/Products/Edit.cshtml pre-filled with the product's current values.
            return View(product);
        }

        // Handles POST /Products/Edit/{id} when the user saves changes on the Edit form.
        [HttpPost]
        // Protects against Cross-Site Request Forgery (CSRF) attacks.
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel model)
        {
            // If form validation failed, re-display the Edit form with validation messages.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Create an HttpClient for calling ProductCrud.API.
            var client = _httpClientFactory.CreateClient("ProductApi");

            // Build the multipart/form-data payload (including replacement image if selected).
            using var form = BuildMultipartContent(model);

            // Send PUT api/products/{id} to update the SQL row and replace the Blob if a new image was sent.
            var response = await client.PutAsync($"api/products/{id}", form);

            // If the API succeeded, redirect back to the product list.
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            // Otherwise, show an error message on the Edit form.
            ModelState.AddModelError(string.Empty, $"API error while updating product (Status: {(int)response.StatusCode}).");
            return View(model);
        }

        // Handles GET /Products/Delete/{id} to show the Delete confirmation page.
        public async Task<IActionResult> Delete(int id)
        {
            // Create an HttpClient for calling ProductCrud.API.
            var client = _httpClientFactory.CreateClient("ProductApi");

            // Fetch the product details to show on the confirmation page.
            var product = await client.GetFromJsonAsync<ProductViewModel>($"api/products/{id}");

            // If the product does not exist, return HTTP 404.
            if (product is null)
            {
                return NotFound();
            }

            // Render Views/Products/Delete.cshtml with the product details.
            return View(product);
        }

        // Handles POST /Products/Delete/{id} when the user confirms deletion.
        [HttpPost, ActionName("Delete")]
        // Protects against Cross-Site Request Forgery (CSRF) attacks.
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Create an HttpClient for calling ProductCrud.API.
            var client = _httpClientFactory.CreateClient("ProductApi");

            // Send DELETE api/products/{id} to remove both the Blob image and the Azure SQL row.
            await client.DeleteAsync($"api/products/{id}");

            // Redirect back to the product list after deletion.
            return RedirectToAction(nameof(Index));
        }
    }
}
