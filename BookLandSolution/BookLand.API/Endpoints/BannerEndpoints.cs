using BookLand.Application.Features.Banners.Commands.Create;
using BookLand.Application.Features.Banners.Commands.Delete;
using BookLand.Application.Features.Banners.Commands.Update;
using BookLand.Application.Features.Banners.Queries.GetAllBanners;
using BookLand.Application.Features.Banners.Queries.GetBannerById;
using BookLand.Application.Features.Banners.Queries.GetBannersPaged;
using BookLand.Application.Dtos.Pagination;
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
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            });

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var response = await sender.Send(new GetBannerByIdQuery(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            });

            group.MapGet("/paged", async ([AsParameters] PagedFilterRequest request, ISender sender) =>
            {
                var response = await sender.Send(new GetBannersPagedQuery { PagedFilterRequest = request });
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            });

            group.MapPost("/", async (CreateBannerCommand request, ISender sender) =>
            {
                var response = await sender.Send(request);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Create));

            group.MapPut("/", async (UpdateBannerCommand request, ISender sender) =>
            {
                var response = await sender.Send(request);
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Update));

            group.MapDelete("/{id:int}", async (int id, ISender sender) =>
            {
                var response = await sender.Send(new DeleteBannerCommand(id));
                return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
            }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Delete));

            return app;
        }
    }
}
