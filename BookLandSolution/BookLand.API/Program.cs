using BookLand.API;
using BookLand.API.Endpoints;
using BookLand.API.Helpers;
using BookLand.Application;
using BookLand.Infrastructure;
using Newtonsoft.Json;
using Scalar.AspNetCore;
using WebApi.Endpoints;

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

// Routing first
app.UseRouting();

app.UseStaticFiles();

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
