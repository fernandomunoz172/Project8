using System.Net.Http.Json;
using Xunit;
using Shouldly;
using Microsoft.AspNetCore.Mvc.Testing;

public class ItemsTests : IntegrationTestBase
{
    public ItemsTests(WebApplicationFactory<Program> f) : base(f) {}

    [Fact]
    public async Task CreateItem_Returns201_ThenGetBySku()
    {
        var create = new {
            sku = "SKU-100",
            item_name = "Energy Drink",
            manufacturer = "Zap Co",
            description = "250ml",
            shelf_price = 2.49m,
            tax_category_id = 1
        };

        var res = await Client.PostAsJsonAsync("/items", create);
        res.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);

        var get = await Client.GetAsync("/items/SKU-100");
        get.EnsureSuccessStatusCode();
    }
}
