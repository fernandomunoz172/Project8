using HeberMart.Api.Data;
using HeberMart.Api.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;


namespace HeberMart.Api.Endpoints;


public static class ItemEndpoints
{
/// <summary>Create or upsert an item.</summary>
public static IEndpointRouteBuilder MapItemEndpoints(this IEndpointRouteBuilder app)
{
var g = app.MapGroup("/items").WithTags("Items");


g.MapPost("", async Task<Results<Created<ItemResponse>, Conflict<string>, BadRequest<string>>>(HeberMartContext db, CreateItemRequest req) =>
{
if (string.IsNullOrWhiteSpace(req.sku) || string.IsNullOrWhiteSpace(req.item_name))
return TypedResults.BadRequest("sku and item_name are required");


var existing = await db.items.FindAsync(req.sku);
if (existing is not null)
{
// Conflict to keep semantics strict; switch to update if you prefer upsert
return TypedResults.Conflict($"Item with SKU {req.sku} already exists.");
}


var entity = new Models.item
{
sku = req.sku,
item_name = req.item_name,
manufacturer = req.manufacturer,
description = req.description,
shelf_price = req.shelf_price,
tax_category_id = req.tax_category_id
};


db.items.Add(entity);
await db.SaveChangesAsync();


var res = new ItemResponse(entity.sku, entity.item_name!, entity.manufacturer, entity.description, entity.shelf_price,  entity.tax_category_id ?? 0);
return TypedResults.Created($"/items/{entity.sku}", res);
})
.Produces<ItemResponse>(StatusCodes.Status201Created)
.Produces<string>(StatusCodes.Status409Conflict)
.Produces<string>(StatusCodes.Status400BadRequest);


g.MapGet("/{sku}", async Task<Results<Ok<ItemResponse>, NotFound>> (HeberMartContext db, string sku) =>
{
var e = await db.items.AsNoTracking().FirstOrDefaultAsync(i => i.sku == sku);
if (e is null) return TypedResults.NotFound();
return TypedResults.Ok(new ItemResponse(e.sku, e.item_name!, e.manufacturer, e.description, e.shelf_price, e.tax_category_id ?? 0));
})
.Produces<ItemResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);


return app;
}
}