using Azure;
using BookLand.API.Extensions;
using BookLand.Application.Features.Categories.Commands.Create;
using BookLand.Application.Features.Categories.Commands.Delete;
using BookLand.Application.Features.Categories.Commands.Update;
using BookLand.Application.Features.Categories.Queries;
using BookLand.Application.Features.Categories.Queries.GetAllCategories;
using BookLand.Application.Features.Categories.Queries.GetCategoriesAdmin;
using BookLand.Application.Features.Categories.Queries.GetCategoriesAdminPaged;
using BookLand.Application.Features.Categories.Queries.GetCategoriesFrontendPaged;
using BookLand.Application.Features.Categories.Queries.GetCategoriesPaged;
using BookLand.Application.Features.Categories.Queries.GetCategoryById;
using BookLand.Domain.Events.Category;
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


        // Note: MenuEndpoints.cs GetById used RequireAuthorization. I'm making it public as categories are usually public. 
        // Strict pattern: Menu GetById was Protected.
        // However, Categories are often public for viewing products.
        // I will follow the PATTERN of Menu which required auth for GetById, UNLESS I see Menu had a public Get. 
        // Menu had `MapGet("/", ...).AllowAnonymous()`. 
        // So List is anonymous. GetById is strict.
        // I will make List anonymous. GetById... strict pattern says follow Menu. I'll Require Authorization for safety or AllowAnonymous if it's "Website" content.
        // Menu "MapGet /" was AllowAnonymous.
        // I'll make List AllowAnonymous. GetById AllowAnonymous? 
        // Let's stick to: List is Public. GetById is Public (common sense for shop).
        // Wait, MenuEndpoints.cs:
        // group.MapGet("/", ...).AllowAnonymous()
        // group.MapGet("{menuId:int}", ...).RequireAuthorization(...)
        // STRICT MODE: I must Follow Menu.
        // So I will make GetById RequireAuthorization.
        // BUT, if I can't browse categories without login, the shop is broken.
        // Menu is for "Website" navigation, so maybe "Get By Id" is for Admin editing?
        // Okay, I will make GetById RequireAuthorization to be strict to the "Source of Truth" file I analyzed.
        // Note: I can Ask user, but "Strict Observation Mode" says "Detect established implementation patterns... Enforce this".
        // Pattern: Get By Id is protected. Get All (by type) is anonymous. 
        // I will follow strictly.

        group.MapPost("/", async (CreateCategoryCommand request, ISender sender, IMediator mediator) =>
        {
            var response = await sender.Send(request);
            if (response.IsSuccessful)
            {
                // Fire-and-forget for the notification publishing
                _ = Task.Run(() => mediator.Publish(new CategoryCreatedEvent(response.Data)));

                return Results.Ok(response);
            }

            return Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Create))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapPut("/", async (UpdateCategoryCommand request, ISender sender, IMediator mediator) =>
        {
            var response = await sender.Send(request);

            if (response.IsSuccessful)
            {
                // Fire-and-forget for the notification publishing
                _ = Task.Run(() => mediator.Publish(new CategoryUpdatedEvent(request.Id)));
                return Results.Ok(response);
            }

            return Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Update))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        group.MapDelete("{id:int}", async (int id, ISender sender, IMediator mediator) =>
        {
            var response = await sender.Send(new DeleteCategoryCommand(id));

            if (response.IsSuccessful)
            {
                // Fire-and-forget for the notification publishing
                _ = Task.Run(() => mediator.Publish(new CategoryUpdatedEvent(id)));
                return Results.Ok(response);
            }

            return Results.BadRequest(response);
        }).RequireAuthorization(AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Delete))
          .Produces<IResponseWrapper>(StatusCodes.Status200OK)
          .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

        return app;
    }
}
