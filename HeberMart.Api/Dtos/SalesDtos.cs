namespace HeberMart.Api.Dtos;


public record CreateSoldItemRequest(string sku, int qty, decimal price_each, decimal sales_tax);
public record CreateSaleRequest(DateOnly sale_date, string cashreg_id, int employee_id, List<CreateSoldItemRequest> items);

public record SoldItemResponse(long sold_item_id, string sku, int qty, decimal price_each, decimal sales_tax);
public record SaleResponse(long sale_id, DateOnly sale_date, string cashreg_id, int? employee_id, List<SoldItemResponse> items);