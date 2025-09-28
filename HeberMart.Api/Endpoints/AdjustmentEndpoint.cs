using HeberMart.Api.Data;
using HeberMart.Api.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;


namespace HeberMart.Api.Endpoints;


public static class AdjustmentsEndpoints
{
/// <summary>Add an inventory adjustment (positive or negative).</summary>
public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder app)
{
var g = app.MapGroup("/inventory").WithTags("Inventory");


g.MapPost("/adjust", async Task<Results<Created<AdjustmentResponse>, BadRequest<string>, NotFound<string>>>(HeberMartContext db, CreateAdjustmentRequest req) =>
{
if (req.adjustment_qty == 0) return TypedResults.BadRequest("adjustment_qty cannot be 0");
var exists = await db.items.AnyAsync(i => i.sku == req.sku);
if (!exists) return TypedResults.NotFound($"Unknown SKU {req.sku}");


var a = new Models.inventory_adjustment
{
adjust_date = req.adjust_date,
sku = req.sku,
adjustment_qty = req.adjustment_qty,
comment = req.comment
};


db.inventory_adjustments.Add(a);
await db.SaveChangesAsync();


return TypedResults.Created($"/inventory/adjust/{a.adjustment_id}", new AdjustmentResponse(a.adjustment_id, a.adjust_date, a.sku, a.adjustment_qty, a.comment));
})
.Produces<AdjustmentResponse>(StatusCodes.Status201Created)
.Produces<string>(StatusCodes.Status400BadRequest)
.Produces<string>(StatusCodes.Status404NotFound);


return app;
}
}