using HeberMart.Web.Components;
using HeberMart.Web.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
var allowedOrigins = new[] { "https://localhost:5240", "http://localhost:5240" }; 

builder.Services.AddCors(o => o.AddPolicy("Blazor", p =>
    p.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()
));



builder.Services.Configure<ApiOptions>(builder.Configuration.GetSection("Api"));
builder.Services.AddHttpClient("api", (sp, http) =>
{
    var opts = sp.GetRequiredService<IOptions<ApiOptions>>().Value; 
    http.BaseAddress = new Uri(opts.BaseUrl);
});

builder.Services.AddScoped<InventoryApi>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new InventoryApi(factory.CreateClient("api"));
});
builder.Services.AddScoped<IHeberMartApi, HeberMartApi>();



builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();
app.UseCors("Blazor");


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
