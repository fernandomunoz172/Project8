namespace HeberMart.Api.Dtos;


public record CreateAdjustmentRequest(DateOnly adjust_date, string sku, int adjustment_qty, string? comment);
public record AdjustmentResponse(long adjustment_id, DateOnly adjust_date, string sku, int adjustment_qty, string? comment);