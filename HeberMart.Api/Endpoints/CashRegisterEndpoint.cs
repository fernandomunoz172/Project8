using HeberMart.Api.Data;
using HeberMart.Api.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
// Dtos/CashRegisterDtos.cs
namespace HeberMart.Api.Dtos;
public record CreateCashRegisterRequest(string cashreg_id);
public record CashRegisterResponse(string cashreg_id);

// Endpoints/CashRegisterEndpoints.cs

public static class CashRegisterEndpoints
{
    public static IEndpointRouteBuilder MapCashRegisterEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/cash-registers").WithTags("CashRegisters");

        g.MapPost("", async Task<Results<Created<CashRegisterResponse>, Conflict<string>>>
            (HeberMartContext db, CreateCashRegisterRequest req) =>
        {
            var exists = await db.cash_registers.AnyAsync(r => r.cashreg_id == req.cashreg_id);
            if (exists) return TypedResults.Conflict($"cash_register '{req.cashreg_id}' already exists.");

            var e = new HeberMart.Api.Models.cash_register
            {
                cashreg_id = req.cashreg_id,
            };

            db.cash_registers.Add(e);
            await db.SaveChangesAsync();

            var res = new CashRegisterResponse(e.cashreg_id);
            return TypedResults.Created($"/cash-registers/{e.cashreg_id}", res);
        })
        .Produces<CashRegisterResponse>(StatusCodes.Status201Created)
        .Produces<string>(StatusCodes.Status409Conflict);

        return app;
    }
}
