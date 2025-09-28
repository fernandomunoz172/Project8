using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

public class AdjustmentsTests : IntegrationTestBase
{
    public AdjustmentsTests(WebApplicationFactory<Program> f) : base(f) { }

    [Fact]
    public async Task Adjust_Returns201()
    {


        var create = new
        {
            adjust_date = "2025-09-02",
            sku = "SKU-3001",
            adjustment_qty = -2,
            comment = "Spillage"
        };
        var res = await Client.PostAsJsonAsync("/inventory/adjust", create);
    
        res.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);
    }
}
