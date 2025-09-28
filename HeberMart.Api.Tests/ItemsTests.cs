using System.Net.Http.Json;
using Xunit;
using Shouldly;
using Microsoft.AspNetCore.Mvc.Testing;

public class ItemsTests : IntegrationTestBase
{
    public ItemsTests(WebApplicationFactory<Program> f) : base(f) { }

    [Fact]
    public async Task CreateItem_Returns201()
    {
        var sku = $"SKU-{Guid.NewGuid():N}".Substring(0, 12);

        var create = new
        {
            sku,
            item_name = "Energy Drink",
            manufacturer = "Zap Co",
            description = "250ml",
            shelf_price = 2.49m,
            tax_category_id = 1
        };

        var res = await Client.PostAsJsonAsync("/items", create);
        res.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);

      
        var get = await Client.GetAsync($"/items/{sku}");
        get.EnsureSuccessStatusCode();
        var item = await get.Content.ReadFromJsonAsync<ItemDto>();
        item!.sku.ShouldBe(sku);
        item.item_name.ShouldBe("Energy Drink");
        item.shelf_price.ShouldBe(2.49m);
    }

    [Fact]
    public async Task GetBySku_Returns200_AndItem()
    {
        var sku = $"SKU-{Guid.NewGuid():N}".Substring(0, 12);

        var create = new
        {
            sku,
            item_name = "Energy Drink",
            manufacturer = "Zap Co",
            description = "250ml",
            shelf_price = 2.49m,
            tax_category_id = 1
        };
        var createRes = await Client.PostAsJsonAsync("/items", create);
        createRes.EnsureSuccessStatusCode();

      
        var get = await Client.GetAsync($"/items/{sku}");

 
        get.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);
        var item = await get.Content.ReadFromJsonAsync<ItemDto>();
        item!.sku.ShouldBe(sku);
        item.item_name.ShouldBe("Energy Drink");
    }


    private sealed class ItemDto
    {
        public string sku { get; set; } = default!;
        public string item_name { get; set; } = default!;
        public string? manufacturer { get; set; }
        public string? description { get; set; }
        public decimal shelf_price { get; set; }
        public int? tax_category_id { get; set; }
    }
}
