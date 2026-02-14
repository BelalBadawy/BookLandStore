using BookLand.API;
using BookLand.API.Endpoints;
using BookLand.API.Helpers;
using BookLand.Application;
using BookLand.Infrastructure;
using BookLand.Infrastructure.Services.Logging;
using Newtonsoft.Json;
using Scalar.AspNetCore;
using WebApi.Endpoints;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// Add OpenAPI
builder.Services.AddOpenApi("v1", options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
        new BearerSchemeTransformer().TransformAsync(document, context, ct)
    );
});

//// Add services
//builder.Services.AddControllers()
//    .AddNewtonsoftJson(opt =>
//        opt.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore);

// Add Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Auth endpoints rate limit - stricter limits for security
    options.AddPolicy("AuthPolicy", httpContext =>
        RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 2,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }));

    // General API rate limit
    options.AddPolicy("ApiPolicy", httpContext =>
        RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 4,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 10
            }));
});

builder.Services.AddCorsAllowAll();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddApiVersioningConfig();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);




var app = builder.Build();

// Note: MapOpenApi should be called only once. The development block below
// configures OpenAPI and Scalar UI and is executed only in Development.

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // app.MapScalarApiReference(); 

    //  Map **Scalar API Reference**, securing it with JWT
    app.MapScalarApiReference(options =>
    {
        options.AddPreferredSecuritySchemes("Bearer");
    });
    //.RequireAuthorization();  // <- Require JWT to view the Scalar UI
}

app.UseHttpsRedirection();

app.UseMiddleware<ErrorHandlingMiddleware>();

// User activity logging middleware
app.UseMiddleware<UserActivityLoggingMiddleware>();

// Routing first
app.UseRouting();

app.UseStaticFiles();

// Rate limiting
app.UseRateLimiter();

// CORS before authentication
app.UseCorsAllowAll();

app.UseInfrastructureAsync().GetAwaiter().GetResult();

app.MapAccountEndpoints();
app.MapCategoryEndpoints();
app.MapBannerEndpoints();
app.MapMenuEndpoints();
app.MapRoleEndpoints();
app.MapUserEndpoints();

app.Run();
