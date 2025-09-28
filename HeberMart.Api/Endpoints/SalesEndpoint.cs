using HeberMart.Api.Data;
using HeberMart.Api.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;


namespace HeberMart.Api.Endpoints;


public static class SaleEndpoints
{
/// <summary>Create a sale with multiple sold items.</summary>
public static IEndpointRouteBuilder MapSaleEndpoints(this IEndpointRouteBuilder app)
{
var g = app.MapGroup("/sales").WithTags("Sales");


g.MapPost("", async Task<Results<Created<SaleResponse>, BadRequest<string>, NotFound<string>>>(HeberMartContext db, CreateSaleRequest req) =>
{
if (req.items is null || req.items.Count == 0)
return TypedResults.BadRequest("At least one sold item is required.");


// Validate items exist
var skus = req.items.Select(i => i.sku).Distinct().ToList();
var items = await db.items.Where(i => skus.Contains(i.sku)).Select(i => i.sku).ToListAsync();
var missing = skus.Except(items).ToList();
if (missing.Count > 0)
return TypedResults.NotFound($"Unknown SKU(s): {string.Join(", ", missing)}");


var s = new Models.sale
{
sale_date = req.sale_date,
cashreg_id = req.cashreg_id,
employee_id = req.employee_id
};


foreach (var it in req.items)
{
if (it.qty <= 0) return TypedResults.BadRequest("qty must be > 0");
s.sold_items.Add(new Models.sold_item
{
sku = it.sku,
qty = it.qty,
price_each = it.price_each,
sales_tax = it.sales_tax
});
}


db.sales.Add(s);
await db.SaveChangesAsync();


    var resp = new SaleResponse(
    s.sale_id,
    s.sale_date,
    s.cashreg_id,
    s.employee_id,
    s.sold_items.Select(x => new SoldItemResponse(x.sold_item_id, x.sku, x.qty, x.price_each, x.sales_tax)).ToList()
    )
    ;

return TypedResults.Created($"/sales/{s.sale_id}", resp);
})
.Produces<SaleResponse>(StatusCodes.Status201Created)
.Produces<string>(StatusCodes.Status400BadRequest)
.Produces<string>(StatusCodes.Status404NotFound);


return app;
}
}