using MyAPI2.Core;
namespace MyAPI2
{
    public static class ProductEndpoints
    {
        public static void MapProductEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/Product").WithTags(nameof(Product));

            group.MapGet("/", () =>
            {
                var products = new Product().GetSampleProducts();
                return products;
            })
            .WithName("GetAllProducts")
            .WithOpenApi();

            group.MapGet("/{id}", (int id) =>
            {
                //return new Product { ID = id };
            })
            .WithName("GetProductById")
            .WithOpenApi();

            group.MapPut("/{id}", (int id, Product input) =>
            {
                return TypedResults.NoContent();
            })
            .WithName("UpdateProduct")
            .WithOpenApi();

            group.MapPost("/", (Product model) =>
            {
                //return TypedResults.Created($"/api/Products/{model.ID}", model);
            })
            .WithName("CreateProduct")
            .WithOpenApi();

            group.MapDelete("/{id}", (int id) =>
            {
                //return TypedResults.Ok(new Product { ID = id });
            })
            .WithName("DeleteProduct")
            .WithOpenApi();
        }
    }
}
