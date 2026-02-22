using BookLand.Application.Features.Banners.Commands.Create;
using BookLand.Application.Features.Banners.Commands.Delete;
using BookLand.Application.Features.Banners.Commands.Update;
using BookLand.Application.Features.Banners.Queries.GetAllBanners;
using BookLand.Application.Features.Banners.Queries.GetAllBannersAdmin;
using BookLand.Application.Features.Banners.Queries.GetBannerById;
using BookLand.Application.Features.Banners.Queries.GetBannerByIdAdmin;
using BookLand.Application.Features.Banners.Queries.GetBannersPaged;
using BookLand.Application.Features.Banners.Queries.GetBannersPagedAdmin;
using BookLand.Application.Dtos.Pagination;
using BookLand.API.Extensions;
using BookLand.Infrastructure.Identity.Constants;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;

namespace BookLand.API.Endpoints
{
    public static class BannerEndpoints
    {
        public static IEndpointRouteBuilder MapBannerEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("api/v{version:apiVersion}/banners")
                .WithTags("Banners");

            // --- Public Endpoints ---
            group.MapGet("/", async (ISender sender) =>
            {
                var response = await sender.Send(new GetAllBannersQuery());
                return response.ToApiResult();
            }).AllowAnonymous();

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var response = await sender.Send(new GetBannerByIdQuery(id));
                return response.ToApiResult();
            }).AllowAnonymous();

            group.MapGet("/paged", async ([AsParameters] PagedFilterRequest request, ISender sender) =>
            {
                var response = await sender.Send(new GetBannersPagedQuery { PagedFilterRequest = request });
                return response.ToApiResult();
            }).AllowAnonymous();

            // --- Admin Endpoints ---
            group.MapGet("/admin", async (ISender sender) =>
            {
                var response = await sender.Send(new GetAllBannersAdminQuery());
                return response.ToApiResult();
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Read));

            group.MapGet("/{id:int}/admin", async (int id, ISender sender) =>
            {
                var response = await sender.Send(new GetBannerByIdAdminQuery(id));
                return response.ToApiResult();
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Read));

            group.MapGet("/paged/admin", async ([AsParameters] PagedFilterRequest request, ISender sender) =>
            {
                var response = await sender.Send(new GetBannersPagedAdminQuery { PagedFilterRequest = request });
                return response.ToApiResult();
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Read));

            group.MapPost("/", async ([FromForm] CreateBannerCommand request, ISender sender) =>
            {
                var response = await sender.Send(request);
                return response.ToApiResult();
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Create))
              .DisableAntiforgery();

            group.MapPut("/", async ([FromForm] UpdateBannerCommand request, ISender sender) =>
            {
                var response = await sender.Send(request);
                return response.ToApiResult();
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Update))
              .DisableAntiforgery();

            group.MapDelete("/{id:int}", async (int id, ISender sender) =>
            {
                var response = await sender.Send(new DeleteBannerCommand(id));
                return response.ToApiResult();
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Delete));

            return app;
        }
    }
}
