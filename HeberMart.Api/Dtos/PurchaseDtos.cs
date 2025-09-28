namespace HeberMart.Api.Dtos;


public record CreatePurchaseItemRequest(string sku, int qty, decimal price_each);
public record CreatePurchaseRequest(int vendor_id, DateOnly purchase_date, decimal? delivery_charge, List<CreatePurchaseItemRequest> items);


public record PurchaseItemResponse(int purchase_item_id, string sku, int qty, decimal price_each);
public record PurchaseResponse(string purchase_id, int vendor_id, DateOnly purchase_date, decimal? delivery_charge, List<PurchaseItemResponse> items);