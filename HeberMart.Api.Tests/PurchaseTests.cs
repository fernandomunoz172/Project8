using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

public class PurchasesTests : IntegrationTestBase
{
    public PurchasesTests(WebApplicationFactory<Program> f) : base(f) {}

    [Fact]
    public async Task CreatePurchase_MultiItem_201()
    {
        // seed required item
        await Client.PostAsJsonAsync("/items", new {
            sku = "SKU-200", item_name = "Bar", shelf_price = 1.00m, manufacturer = "", description = "", tax_category_id = 1
        });

        var req = new {
            vendor_id = 1,
            purchase_date = "2025-09-01",
            delivery_charge = 5.00m,
            items = new[] {
                new { sku = "SKU-200", qty = 10, price_each = 0.60m }
            }
        };

        var res = await Client.PostAsJsonAsync("/purchases", req);
        res.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);
    }
}
