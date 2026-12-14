// Import Entity Framework Core to register SQL Server DbContext.
using Microsoft.EntityFrameworkCore;
// Import our AppDbContext class.
using ProductCrud.API.Data;
// Import our IBlobService and BlobService classes.
using ProductCrud.API.Services;

// Create the WebApplicationBuilder which sets up configuration, logging, and Dependency Injection.
var builder = WebApplication.CreateBuilder(args);

// Register MVC/Web API controller services with the DI container.
builder.Services.AddControllers();

// Register OpenAPI document generation (built-in .NET OpenAPI support).
builder.Services.AddOpenApi();

// Register AppDbContext with Entity Framework Core using the Azure SQL connection string and retry logic for Serverless auto-pause wake-ups.
builder.Services.AddDbContext<AppDbContext>(options =>
    // Configure SQL Server provider with automatic retries when Azure SQL Serverless wakes from auto-pause.
    options.UseSqlServer(
        // Read the Azure SQL connection string from appsettings.
        builder.Configuration.GetConnectionString("DefaultConnection"),
        // Enable transient retry resiliency (handles Error 40613 during Serverless resume).
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            // Retry up to 5 times before throwing an error.
            maxRetryCount: 5,
            // Wait up to 30 seconds between retries to give Azure SQL time to wake up.
            maxRetryDelay: TimeSpan.FromSeconds(30),
            // Use default Azure SQL transient error numbers (includes 40613).
            errorNumbersToAdd: null)));

// Register IBlobService with Scoped lifetime so one BlobService instance is created per HTTP request.
builder.Services.AddScoped<IBlobService, BlobService>();

// Build the WebApplication pipeline from the configured services.
var app = builder.Build();

// Enable OpenAPI endpoint only when running in the Development environment.
if (app.Environment.IsDevelopment())
{
    // Exposes the OpenAPI specification JSON at /openapi/v1.json.
    app.MapOpenApi();
}

// Redirect all HTTP requests to HTTPS for security.
app.UseHttpsRedirection();

// Enable authorization middleware for protecting endpoints if configured.
app.UseAuthorization();

// Map attribute-routed API controllers (like ProductsController) to incoming HTTP requests.
app.MapControllers();

// Start the web server and begin listening for incoming HTTP requests.
app.Run();
