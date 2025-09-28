using Microsoft.AspNetCore.Mvc.Testing;

public class AdminResetTests : IntegrationTestBase
{
    public AdminResetTests(WebApplicationFactory<Program> f) : base(f) {}

    [Fact]
    public async Task Reset_Returns200()
    {
        var res = await Client.GetAsync("/admin/reset");
        res.EnsureSuccessStatusCode();
    }
}
