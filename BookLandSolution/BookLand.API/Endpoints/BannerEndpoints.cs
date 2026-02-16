using BookLand.Application.Features.Banners.Commands.Create;
using BookLand.Application.Features.Banners.Commands.Delete;
using BookLand.Application.Features.Banners.Commands.Update;
using BookLand.Application.Features.Banners.Queries.GetAllBanners;
using BookLand.Application.Features.Banners.Queries.GetBannerById;
using BookLand.Application.Features.Banners.Queries.GetBannersPaged;
using BookLand.Application.Dtos.Pagination;
using BookLand.API.Extensions;
using BookLand.Infrastructure.Identity.Constants;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BookLand.API.Endpoints
{
    public static class BannerEndpoints
    {
        public static IEndpointRouteBuilder MapBannerEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("api/v{version:apiVersion}/banners")
                .WithTags("Banners");

            group.MapGet("/", async (ISender sender) =>
            {
                var response = await sender.Send(new GetAllBannersQuery());
                return response.ToApiResult();
            });

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var response = await sender.Send(new GetBannerByIdQuery(id));
                return response.ToApiResult();
            });

            group.MapGet("/paged", async ([AsParameters] PagedFilterRequest request, ISender sender) =>
            {
                var response = await sender.Send(new GetBannersPagedQuery { PagedFilterRequest = request });
                return response.ToApiResult();
            });

            group.MapPost("/", async (CreateBannerCommand request, ISender sender) =>
            {
                var response = await sender.Send(request);
                return response.ToApiResult();
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Create));

            group.MapPut("/", async (UpdateBannerCommand request, ISender sender) =>
            {
                var response = await sender.Send(request);
                return response.ToApiResult();
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Update));

            group.MapDelete("/{id:int}", async (int id, ISender sender) =>
            {
                var response = await sender.Send(new DeleteBannerCommand(id));
                return response.ToApiResult();
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Delete));

            return app;
        }
    }
}
