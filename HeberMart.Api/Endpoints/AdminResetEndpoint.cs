using HeberMart.Api.Data;
using Microsoft.EntityFrameworkCore;


namespace HeberMart.Api.Endpoints;


public static class AdminEndpoints
{
/// <summary>Resets data created by requests (.http) – truncates transactional tables.</summary>
public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
{
var g = app.MapGroup("/admin").WithTags("Admin");


g.MapGet("/reset", async Task<IResult> (HeberMartContext db) =>
{
// Adjust schema if needed; assumes search_path set so unqualified names hit your schema
var sql = @"
TRUNCATE TABLE ""sold_item"" RESTART IDENTITY CASCADE;
TRUNCATE TABLE ""sale"" RESTART IDENTITY CASCADE;
TRUNCATE TABLE ""purchase_item"" RESTART IDENTITY CASCADE;
TRUNCATE TABLE ""purchase"" RESTART IDENTITY CASCADE;
TRUNCATE TABLE ""inventory_adjustment"" RESTART IDENTITY CASCADE;";


await db.Database.ExecuteSqlRawAsync(sql);
return Results.Ok(new { message = "Reset complete" });
})
.Produces(StatusCodes.Status200OK);


return app;
}
}