using BlazorApp;
using BlazorApp.Services;
using BookLand.BlazorApp;
using BookLand.BlazorApp.Providers;
using BookLand.BlazorApp.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

// Create the WebAssembly host builder
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Register root components
// These define where Blazor will render in the HTML
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Register the logging service as a singleton
// This ensures a single instance is shared across the entire application
var isDevelopment = builder.HostEnvironment.IsDevelopment();
builder.Services.AddSingleton<ILoggingService>(new ConsoleLoggingService(isDevelopment));

// Register the JS Interop Service
builder.Services.AddSingleton<IBooklandJs, BooklandJs>();

// Register the asset loader service for dynamic CSS/JS loading
builder.Services.AddScoped<AssetLoaderService>();

// Register memory cache
builder.Services.AddMemoryCache();

// Load application configuration from appsettings.json
// This file contains settings like the API base address
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// Register HttpClient as a "Typed Client" for ApiClient
// This is the recommended pattern for HttpClient in Blazor WebAssembly
// The DI container will:
// 1. Create a single HttpClient instance per scope
// 2. Configure it with the base address from appsettings.json
// 3. Inject it into ApiClient automatically
builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
{
    // Read the BaseAddress from configuration
    var baseAddress = builder.Configuration["BaseAddress"];
    if (!string.IsNullOrEmpty(baseAddress))
    {
        client.BaseAddress = new Uri(baseAddress);
    }
    else
    {
        // Fallback to the app's own address (for development)
        client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
    }
});



// NOTE: The AddHttpClient call above already registers IApiClient and ApiClient
// No need to register them again with AddScoped

// Register token provider for managing authentication tokens in local storage
builder.Services.AddScoped<ITokenProvider, LocalStorageTokenProvider>();

// Register account service for login, logout, and password management
builder.Services.AddScoped<IAccountService, AccountService>();

// Register repositories
//builder.Services.AddScoped<BlazorApp.Services.Repositories.IMenuRepository, BlazorApp.Services.Repositories.MenuRepository>();
//builder.Services.AddScoped<BlazorApp.Services.Repositories.IBannerRepository, BlazorApp.Services.Repositories.BannerRepository>();
//builder.Services.AddScoped<BlazorApp.Services.Repositories.IProductRepository, BlazorApp.Services.Repositories.ProductRepository>();
//builder.Services.AddScoped<BlazorApp.Services.Repositories.ICategoryRepository, BlazorApp.Services.Repositories.CategoryRepository>();
//builder.Services.AddScoped<BlazorApp.Services.Repositories.ITagRepository, BlazorApp.Services.Repositories.TagRepository>();
//builder.Services.AddScoped<BlazorApp.Services.Repositories.IAttributeRepository, BlazorApp.Services.Repositories.AttributeRepository>();

// Register Blazored LocalStorage for browser storage access
builder.Services.AddLocalStorageServices();

// Register authentication services
// These enable the [Authorize] attribute and AuthorizeView component
builder.Services.AddAuthorizationCore();

// Add cascading authentication state
// This makes the authentication state available to all components via CascadingAuthenticationState
builder.Services.AddCascadingAuthenticationState();

// Register the custom authentication state provider
// This provider reads tokens from local storage and builds the user's claims
builder.Services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>();

// Build the application
var app = builder.Build();

// Run the application
await app.RunAsync();
