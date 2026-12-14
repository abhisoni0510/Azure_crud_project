// Import Azure Blob Storage client classes (BlobServiceClient, BlobContainerClient).
using Azure.Storage.Blobs;
// Import BlobHttpHeaders and PublicAccessType enums for setting Content-Type and container access.
using Azure.Storage.Blobs.Models;

// Define the Services namespace inside ProductCrud.API.
namespace ProductCrud.API.Services
{
    // Concrete implementation of IBlobService that talks to Azure Blob Storage.
    public class BlobService : IBlobService
    {
        // Holds the Azure Blob container client pointing to our "product-images" container.
        private readonly BlobContainerClient _containerClient;

        // Constructor injects IConfiguration to read the Storage connection string and container name.
        public BlobService(IConfiguration configuration)
        {
            // Read the Storage Account connection string from appsettings; throw a clear error if missing.
            var connectionString = configuration["AzureStorage:ConnectionString"]
                ?? throw new InvalidOperationException("AzureStorage:ConnectionString is missing in configuration.");

            // Read the container name from appsettings, defaulting to "product-images" if not specified.
            var containerName = configuration["AzureStorage:ContainerName"] ?? "product-images";

            // Create the top-level BlobServiceClient using the Storage Account connection string.
            var blobServiceClient = new BlobServiceClient(connectionString);

            // Get a reference to the specific container ("product-images").
            _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
        }

        // Uploads the given IFormFile to Azure Blob Storage and returns its public HTTPS URL.
        public async Task<string> UploadAsync(IFormFile file)
        {
            // Ensure the container exists and allows public read access for blobs (safe no-op if it already exists).
            await _containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            // Extract the original file extension (e.g., ".jpg", ".png") to preserve file type.
            var extension = Path.GetExtension(file.FileName);

            // Generate a globally unique blob filename using a GUID so uploads never overwrite each other.
            var uniqueBlobName = $"{Guid.NewGuid()}{extension}";

            // Get a BlobClient reference for the new unique blob name inside the container.
            var blobClient = _containerClient.GetBlobClient(uniqueBlobName);

            // Set the HTTP Content-Type header (e.g., "image/jpeg") so browsers display the image instead of downloading it.
            var headers = new BlobHttpHeaders
            {
                ContentType = file.ContentType
            };

            // Open a read stream from the uploaded form file (disposed automatically after upload).
            await using var stream = file.OpenReadStream();

            // Upload the file stream to Azure Blob Storage along with its Content-Type header.
            await blobClient.UploadAsync(stream, new BlobUploadOptions { HttpHeaders = headers });

            // Return the full public URL of the uploaded blob to save in Azure SQL.
            return blobClient.Uri.ToString();
        }

        // Deletes a blob from Azure Blob Storage given its stored public URL.
        public async Task DeleteAsync(string imageUrl)
        {
            // If the URL is null or empty, there is nothing to delete so return early.
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return;
            }

            // Try to parse the string into a valid Uri object; if invalid, exit safely without crashing.
            if (!Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri))
            {
                return;
            }

            // Extract just the blob filename from the end of the URL path (e.g., "guid.jpg") and unescape any %20 characters.
            var blobName = Uri.UnescapeDataString(Path.GetFileName(uri.LocalPath));

            // If no filename was found in the URL, exit safely.
            if (string.IsNullOrWhiteSpace(blobName))
            {
                return;
            }

            // Get a BlobClient reference for the target blob in our container.
            var blobClient = _containerClient.GetBlobClient(blobName);

            // Delete the blob if it exists in Azure Storage (avoids throwing 404 if already removed).
            await blobClient.DeleteIfExistsAsync();
        }
    }
}
