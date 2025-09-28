using HeberMart.Api.Data;
using HeberMart.Api.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
public static class PurchaseEndpoints
{
/// <summary>Create a purchase with multiple purchase items.</summary>
public static IEndpointRouteBuilder MapPurchaseEndpoints(this IEndpointRouteBuilder app)
{
var g = app.MapGroup("/purchases").WithTags("Purchases");


g.MapPost("", async Task<Results<Created<PurchaseResponse>, BadRequest<string>, NotFound<string>>>(HeberMartContext db, CreatePurchaseRequest req) =>
{
if (req.items is null || req.items.Count == 0)
return TypedResults.BadRequest("At least one purchase item is required.");


// Validate items exist
var skus = req.items.Select(i => i.sku).Distinct().ToList();
var items = await db.items.Where(i => skus.Contains(i.sku)).Select(i => i.sku).ToListAsync();
var missing = skus.Except(items).ToList();
if (missing.Count > 0)
return TypedResults.NotFound($"Unknown SKU(s): {string.Join(", ", missing)}");


var p = new HeberMart.Api.Models.purchase
{
    purchase_id = Guid.NewGuid().ToString("N").Substring(0, 8), // generate short ID
    vendor_id = req.vendor_id,
    purchase_date = req.purchase_date,
    delivery_charge = req.delivery_charge ?? 0m
};


foreach (var it in req.items)
{
if (it.qty <= 0) return TypedResults.BadRequest("qty must be > 0");
p.purchase_items.Add(new HeberMart.Api.Models.purchase_item
{
sku = it.sku,
qty = it.qty,
price_each = it.price_each
});
}


db.purchases.Add(p);
await db.SaveChangesAsync();


var resp = new PurchaseResponse(
p.purchase_id,
p.vendor_id,
p.purchase_date,
p.delivery_charge,
p.purchase_items.Select(x => new PurchaseItemResponse(x.purchase_item_id, x.sku, x.qty, x.price_each)).ToList()
);


return TypedResults.Created($"/purchases/{p.purchase_id}", resp);
})
.Produces<PurchaseResponse>(StatusCodes.Status201Created)
.Produces<string>(StatusCodes.Status400BadRequest)
.Produces<string>(StatusCodes.Status404NotFound);


return app;
}
}