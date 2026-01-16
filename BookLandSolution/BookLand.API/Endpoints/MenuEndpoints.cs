using BookLand.Application.Features.Menus.Commands.Create;
using BookLand.Application.Features.Menus.Commands.Delete;
using BookLand.Application.Features.Menus.Commands.Update;
using BookLand.Application.Features.Menus.Queries;
using BookLand.Application.Features.Menus.Queries.GetAllMenus;
using BookLand.Application.Features.Menus.Queries.GetAllMenusForList;
using BookLand.Application.Features.Menus.Queries.GetMenuById;

namespace BookLand.API.Endpoints;

public static class MenuEndpoints
{
    public static IEndpointRouteBuilder MapMenuEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v{version:apiVersion}/menus")
                       .WithTags("Menus");

        group.MapGet("/", async ([FromQuery] string? type, ISender sender) =>
        {
            var response = await sender.Send(new GetAllByTypeQuery(type));
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).AllowAnonymous()
          .Produces<IResponseWrapper<List<MenuResponse>>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);


        group.MapGet("for-list", async (string type, ISender sender) =>
        {
            var response = await sender.Send(new GetAllMenusForListByTypeQuery(type));
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Menus, AppAction.Read))
          .Produces<IResponseWrapper<List<MenuLookupDto>>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapGet("{menuId:int}", async (int menuId, ISender sender) =>
        {
            var response = await sender.Send(new GetMenuByIdQuery(menuId));
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Menus, AppAction.Read))
          .Produces<IResponseWrapper<MenuResponse>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapPost("/", async (CreateMenuCommand request, ISender sender) =>
        {
            var response = await sender.Send(request);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Menus, AppAction.Create))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapPut("/", async (UpdateMenuCommand request, ISender sender) =>
        {
            var response = await sender.Send(request);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Menus, AppAction.Update))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapDelete("{menuId:int}", async (int menuId, ISender sender) =>
        {
            var response = await sender.Send(new DeleteMenuCommand(menuId));
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Menus, AppAction.Delete))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        return app;
    }
}