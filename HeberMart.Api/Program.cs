using Microsoft.EntityFrameworkCore;

using HeberMart.Api.Data; 
using HeberMart.Api.Endpoints;
using HeberMart.Api.Dtos;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<HeberMartContext>(options =>
{
// Pull from configuration (user-secrets in dev, Testcontainers in tests)
var cs = builder.Configuration.GetConnectionString("HeberMart");
if (!string.IsNullOrWhiteSpace(cs))
	options.UseNpgsql(cs);
});


var app = builder.Build();


app.MapGet("/", () => "HeberMart API running");


// Endpoint groups
app.MapItemEndpoints();
app.MapPurchaseEndpoints();
app.MapSaleEndpoints();
app.MapInventoryReportEndpoints();
app.MapInventoryEndpoints();
app.MapCashRegisterEndpoints();
app.MapAdminEndpoints();



app.Run();

public partial class Program { }