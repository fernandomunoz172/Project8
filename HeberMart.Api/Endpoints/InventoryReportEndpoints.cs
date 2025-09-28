using HeberMart.Api.Data;
using HeberMart.Api.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

public static class InventoryReportEndpoints
{
    public static IEndpointRouteBuilder MapInventoryReportEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/inventory").WithTags("Inventory");

        g.MapGet("/report", async Task<Ok<InventoryReport>> (HeberMartContext db) =>
        {
            var purchases = await db.purchase_items
                .GroupBy(pi => pi.sku)
                .Select(g => new { sku = g.Key, qty = g.Sum(x => (int?)x.qty) ?? 0, avg = g.Average(x => (decimal?)x.price_each) ?? 0m })
                .ToListAsync();

            var sold = await db.sold_items
                .GroupBy(si => si.sku)
                .Select(g => new { sku = g.Key, qty = g.Sum(x => (int?)x.qty) ?? 0, avg = g.Average(x => (decimal?)x.price_each) ?? 0m })
                .ToListAsync();

            var adj = await db.inventory_adjustments
                .GroupBy(a => a.sku)
                .Select(g => new { sku = g.Key, qty = g.Sum(x => (int?)x.adjustment_qty) ?? 0 })
                .ToListAsync();

            var purchasesDict = purchases.ToDictionary(x => x.sku, x => x);
            var soldDict = sold.ToDictionary(x => x.sku, x => x);
            var adjDict = adj.ToDictionary(x => x.sku, x => x.qty);

            var items = await db.items.AsNoTracking().ToListAsync();
            var rows = new List<InventoryRow>();

            foreach (var it in items)
            {
                purchasesDict.TryGetValue(it.sku, out var p);
                soldDict.TryGetValue(it.sku, out var s);
                var a = adjDict.TryGetValue(it.sku, out var q) ? q : 0;

                var onHand = (p?.qty ?? 0) + a - (s?.qty ?? 0);
                var avgPurchase = p?.avg ?? 0m;
                var avgSale = s?.avg ?? 0m;

                rows.Add(new InventoryRow(it.sku, it.item_name ?? it.sku, it.shelf_price, onHand, avgPurchase, avgSale));
            }

            return TypedResults.Ok(new InventoryReport(DateTime.UtcNow, rows));
        })
        .Produces<InventoryReport>(StatusCodes.Status200OK);

        return app;
    }
}
