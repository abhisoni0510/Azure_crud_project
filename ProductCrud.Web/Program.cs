// Create the WebApplicationBuilder which sets up configuration, logging, and Dependency Injection.
var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers and Razor views with the DI container.
builder.Services.AddControllersWithViews();

// Read the API base URL from appsettings.json (throws a clear error if missing).
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? throw new InvalidOperationException("ApiSettings:BaseUrl is missing in appsettings.json.");

// Register a named HttpClient ("ProductApi") pre-configured with the ProductCrud.API base address.
builder.Services.AddHttpClient("ProductApi", client =>
{
    // Set the base URL so controllers can call relative paths like "api/products".
    client.BaseAddress = new Uri(apiBaseUrl);
});

// Build the WebApplication pipeline.
var app = builder.Build();

// Configure error handling and HSTS only when not running in Development.
if (!app.Environment.IsDevelopment())
{
    // Route unhandled exceptions to the Home/Error page.
    app.UseExceptionHandler("/Home/Error");
    // Enforce HTTP Strict Transport Security (30 days default) in production.
    app.UseHsts();
}

// Redirect all HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Enable endpoint routing for MVC controllers.
app.UseRouting();

// Enable authorization middleware.
app.UseAuthorization();

// Serve static assets (CSS, JS, Bootstrap) with ASP.NET Core asset mapping.
app.MapStaticAssets();

// Map the default MVC route pattern: /{controller}/{action}/{id?}.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Start the MVC web application.
app.Run();
