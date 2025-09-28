// Endpoints/AdminEndpoints.cs
using HeberMart.Api.Data;
using Microsoft.EntityFrameworkCore;

public static class AdminEndpoints
{
    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/admin").WithTags("Admin");

        g.MapGet("/reset", async (HeberMartContext db) =>
        {
            // fully-qualify with schema
            var sql = @"
                TRUNCATE TABLE hebermart01.sold_item RESTART IDENTITY CASCADE;
                TRUNCATE TABLE hebermart01.sale RESTART IDENTITY CASCADE;
                TRUNCATE TABLE hebermart01.purchase_item RESTART IDENTITY CASCADE;
                TRUNCATE TABLE hebermart01.purchase RESTART IDENTITY CASCADE;
                TRUNCATE TABLE hebermart01.inventory_adjustment RESTART IDENTITY CASCADE;";
            await db.Database.ExecuteSqlRawAsync(sql);
            return Results.Ok(new { message = "Reset complete" });
        });

        return app;
    }
}
