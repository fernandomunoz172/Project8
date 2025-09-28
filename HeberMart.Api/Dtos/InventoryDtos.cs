namespace HeberMart.Api.Dtos;


public record InventoryRow(
string sku,
string item_name,
decimal shelf_price,
int on_hand,
decimal avg_purchase_price,
decimal avg_sale_price
);


public record InventoryReport(
DateTime generated_utc,
List<InventoryRow> items
);