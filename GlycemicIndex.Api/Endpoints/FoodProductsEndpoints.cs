using GlycemicIndex.Application.Services;

namespace GlycemicIndex.Api.Endpoints;

public static class FoodProductsEndpoints
{
    public static void MapFoodProductsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/food-products", async (
                IFoodProductsService foodProductsService,
                string? search,
                int page = 1,
                int pageSize = 20,
                CancellationToken cancellationToken = default) =>
            {
                var result = await foodProductsService.SearchAsync(search, page, pageSize, cancellationToken);
                return Results.Ok(result);
            })
            .WithName("SearchFoodProducts");

        app.MapGet("/api/food-products/{id:int}", async (
                int id,
                IFoodProductsService foodProductsService,
                CancellationToken cancellationToken = default) =>
            {
                var product = await foodProductsService.GetByIdAsync(id, cancellationToken);
                return product is null ? Results.NotFound() : Results.Ok(product);
            })
            .WithName("GetFoodProduct");
    }
}