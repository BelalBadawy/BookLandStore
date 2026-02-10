using BookLand.API.Extensions;
using BookLand.Application.Features.Categories.Commands.Create;
using BookLand.Application.Features.Categories.Commands.Delete;
using BookLand.Application.Features.Categories.Commands.Update;
using BookLand.Application.Features.Categories.Events;
using BookLand.Application.Features.Categories.Queries;
using BookLand.Application.Features.Categories.Queries.GetAllCategories;
using BookLand.Application.Features.Categories.Queries.GetCategoriesAdmin;
using BookLand.Application.Features.Categories.Queries.GetCategoriesAdminPaged;
using BookLand.Application.Features.Categories.Queries.GetCategoriesPaged;
using BookLand.Application.Features.Categories.Queries.GetCategoryById;
using BookLand.Infrastructure.Identity.Permissions;

namespace BookLand.API.Endpoints;

public static class CategoryEndpoints
{
    public static IEndpointRouteBuilder MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v{version:apiVersion}/categories")
                       .WithTags("Categories");

        group.MapGet("/", async (ISender sender) =>
        {
            var response = await sender.Send(new GetAllCategoriesQuery());
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).AllowAnonymous()
          .Produces<IResponseWrapper<List<CategoryListDto>>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapGet("/admin", async (ISender sender) =>
        {
            var response = await sender.Send(new GetAllCategoriesAdminQuery());
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Read))
          .Produces<IResponseWrapper<List<CategoryListAdminDto>>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);


        group.MapGet("/for-list", async (ISender sender) =>
        {
            var query = new GetAllCategoriesForListQuery();
            var result = await sender.Send(query);
            return result.IsSuccessful ? Results.Ok(result) : Results.BadRequest(result);
        })
           .Produces<IResponseWrapper<List<CategoryLookupDto>>>()
           .WithName("GetCategoriesForList");



        group.MapGet("/paged", async ([AsParameters] PagedFilterRequest request, ISender sender) =>
        {
            var response = await sender.Send(new GetCategoriesPagedQuery { PagedFilterRequest = request });
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).AllowAnonymous()
          .Produces<IResponseWrapper<PagedResult<CategoryResponse>>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapGet("/paged/admin", async ([AsParameters] PagedFilterRequest request, ISender sender) =>
        {
            var response = await sender.Send(new GetCategoriesPagedAdminQuery { PagedFilterRequest = request });
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Read))
          .Produces<IResponseWrapper<PagedResult<BookLand.Application.Features.Categories.Queries.GetCategoriesAdminPaged.CategoryAdminResponse>>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);


        group.MapGet("{id:int}", async (int id, ISender sender) =>
        {
            var response = await sender.Send(new GetCategoryByIdQuery(id));
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).AllowAnonymous()
          .Produces<IResponseWrapper<CategoryDto>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapGet("{id:int}/admin", async (int id, ISender sender) =>
        {
            var response = await sender.Send(new GetCategoryByIdAdminQuery(id));
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequirePermissions(
                                PermissionOperator.Any,
                                AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Create),
                                AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Update)
                            )
          .Produces<IResponseWrapper<CategoryAdminDto>>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapPost("/", async (CreateCategoryCommand request, ISender sender) =>
        {
            var response = await sender.Send(request);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

        }).RequireAuthorization(AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Create))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapPut("/", async (UpdateCategoryCommand request, ISender sender) =>
        {
            var response = await sender.Send(request);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Update))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapDelete("{id:int}", async (int id, ISender sender) =>
        {
            var response = await sender.Send(new DeleteCategoryCommand(id));
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

        }).RequireAuthorization(AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Delete))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        return app;
    }
}
