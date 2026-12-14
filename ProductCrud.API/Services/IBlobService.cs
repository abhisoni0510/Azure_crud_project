// Define the Services namespace for business logic and external Azure integrations.
namespace ProductCrud.API.Services
{
    // Interface defining Azure Blob Storage operations so controllers stay decoupled and testable.
    public interface IBlobService
    {
        // Uploads an image file to Azure Blob Storage and returns its public URL.
        Task<string> UploadAsync(IFormFile file);

        // Deletes an existing blob from Azure Blob Storage using its full URL.
        Task DeleteAsync(string imageUrl);
    }
}
