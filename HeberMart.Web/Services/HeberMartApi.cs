using System.Net.Http.Json;
using HeberMart.Web.Models;
using Microsoft.Extensions.Options;

namespace HeberMart.Web.Services;

public sealed class HeberMartApi(HttpClient _http) : IHeberMartApi
{
    public async Task<InventoryReport> GetInventoryReport()
    {
        var res = await _http.GetFromJsonAsync<InventoryReport>("/inventory/report");
        return res ?? new InventoryReport(DateTime.MinValue, new());
    }
  public async Task CreateItem(CreateItemRequest req, CancellationToken ct = default)
    {
        var res = await _http.PostAsJsonAsync("/items", req, ct);
        res.EnsureSuccessStatusCode();
    }
}
