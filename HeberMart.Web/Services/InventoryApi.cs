// HeberMart.Web/Services/InventoryApi.cs
using System.Net.Http.Json;
using HeberMart.Web.Models;

namespace HeberMart.Web.Services;

public class InventoryApi
{
    private readonly HttpClient _http;
    public InventoryApi(HttpClient http) => _http = http;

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
