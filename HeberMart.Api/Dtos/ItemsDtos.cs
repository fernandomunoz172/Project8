namespace HeberMart.Api.Dtos;


public record CreateItemRequest(
string sku,
string item_name,
string? manufacturer,
string? description,
decimal shelf_price,
int tax_category_id
);


public record ItemResponse(
string sku,
string item_name,
string? manufacturer,
string? description,
decimal shelf_price,
int tax_category_id
);