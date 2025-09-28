using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

public class AdjustmentsTests : IntegrationTestBase
{
    public AdjustmentsTests(WebApplicationFactory<Program> f) : base(f) {}

    [Fact]
    public async Task Adjust_Returns201()
    {
        await Client.PostAsJsonAsync("/items", new {
            sku = "SKU-400", item_name = "Widget", shelf_price = 3.99m, manufacturer = "", description = "", tax_category_id = 1
        });

        var res = await Client.PostAsJsonAsync("/inventory/adjust", new {
            adjust_date = "2025-09-03",
            sku = "SKU-400",
            adjustment_qty = -1,
            comment = "Shrink"
        });
        res.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);
    }
}
