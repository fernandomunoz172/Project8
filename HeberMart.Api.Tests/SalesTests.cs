using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

public class SalesTests : IntegrationTestBase
{
    public SalesTests(WebApplicationFactory<Program> f) : base(f) { }

    [Fact]
    public async Task CreateSale_MultiItem_201()
    {
        // Seed item
        await Client.PostAsJsonAsync("/items", new
        {
            sku = "SKU-3001",
            item_name = "Snack",
            shelf_price = 1.20m,
            manufacturer = "",
            description = "",
            tax_category_id = 1
        });

        // Seed employee
        await Client.PostAsJsonAsync("/employees", new
        {
            employee_id = 3,
            full_name = "Test Employee"
        });

        // Seed cash register
        await Client.PostAsJsonAsync("/cashregisters", new
        {
            cashreg_id = "Reg12"
        });

        var req = new
        {
            sale_date = "2025-09-02",
            cashreg_id = "Reg12",
            employee_id = 3,
            items = new[] {   // 👈 make sure matches your DTO: items or sold_items
            new { sku = "SKU-3001", qty = 2, price_each = 1.20m, sales_tax = 0.10m }
        }
        };

        var res = await Client.PostAsJsonAsync("/sales", req);
        res.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);
    }
}
