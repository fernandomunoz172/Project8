using HeberMart.Web.Models;
namespace HeberMart.Web.Services;

public interface IHeberMartApi
{
    Task<InventoryReport> GetInventoryReport();
    Task CreateItem(CreateItemRequest req, CancellationToken ct = default);
}
