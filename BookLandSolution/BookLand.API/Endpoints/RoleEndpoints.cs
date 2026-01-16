using BookLand.Application.Features.Roles;
using BookLand.Application.Features.Roles.Commands;
using BookLand.Application.Features.Roles.Queries;

namespace WebApi.Endpoints;

public static class RoleEndpoints
{
    public static IEndpointRouteBuilder MapRoleEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v{version:apiVersion}/roles")
                       .WithTags("Roles")
                       .RequireAuthorization();

        group.MapPost("/", async (CreateRoleRequest request, ISender sender) =>
        {
            var response = await sender.Send(new CreateRoleCommand { CreateRole = request });
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Identity, AppFeature.Roles, AppAction.Create))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapGet("all", async (ISender sender) =>
        {
            var response = await sender.Send(new GetRolesQuery());
            return response.IsSuccessful ? Results.Ok(response) : Results.NotFound(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Identity, AppFeature.Roles, AppAction.Read))
          .Produces<IResponseWrapper<List<RoleResponse>>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status404NotFound);

        group.MapPut("/", async (UpdateRoleRequest updateRole, ISender sender) =>
        {
            var response = await sender.Send(new UpdateRoleCommand { UpdateRole = updateRole });
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Identity, AppFeature.Roles, AppAction.Update))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapGet("{roleId:int}", async (int roleId, ISender sender) =>
        {
            var response = await sender.Send(new GetRoleByIdQuery { RoleId = roleId });
            return response.IsSuccessful ? Results.Ok(response) : Results.NotFound(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Identity, AppFeature.Roles, AppAction.Read))
          .Produces<IResponseWrapper<RoleResponse>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status404NotFound);

        group.MapDelete("{roleId:int}", async (int roleId, ISender sender) =>
        {
            var response = await sender.Send(new DeleteRoleCommand { RoleId = roleId });
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Identity, AppFeature.Roles, AppAction.Delete))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapGet("permissions/{roleId:int}", async (int roleId, ISender sender) =>
        {
            var response = await sender.Send(new GetPermissionsQuery { RoleId = roleId });
            return response.IsSuccessful ? Results.Ok(response) : Results.NotFound(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Identity, AppFeature.Roles, AppAction.Read))
          .Produces<IResponseWrapper<RoleClaimResponse>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status404NotFound);

        group.MapPut("update-permissions", async (UpdateRoleClaimsRequest request, ISender sender) =>
        {
            var response = await sender.Send(new UpdateRolePermissionsCommand { UpdateRoleClaims = request });
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Identity, AppFeature.Roles, AppAction.Update))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        return app;
    }
}