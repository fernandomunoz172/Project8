using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HeberMart.Web.Models;

public record InventoryReport(
    [property: JsonPropertyName("generated_utc")] DateTime GeneratedUtc,
    [property: JsonPropertyName("items")] List<InventoryRow> Items
);

public record InventoryRow(
    [property: JsonPropertyName("sku")] string Sku,
    [property: JsonPropertyName("item_name")] string ItemName,
    [property: JsonPropertyName("shelf_price")] decimal ShelfPrice,
    [property: JsonPropertyName("on_hand")] int OnHand,
    [property: JsonPropertyName("avg_purchase_price")] decimal AvgPurchasePrice,
    [property: JsonPropertyName("avg_sale_price")] decimal AvgSalePrice
);


public sealed class CreateItemRequest
{
    [Required, StringLength(20, MinimumLength = 1)]
    public string sku { get; set; } = "";

    [Required, StringLength(120)]
    public string item_name { get; set; } = "";

    [Range(0, 999999)]
    public decimal shelf_price { get; set; }

    [StringLength(120)]
    public string? manufacturer { get; set; }

    public string? description { get; set; }

    public int? tax_category_id { get; set; } = 1;
}
