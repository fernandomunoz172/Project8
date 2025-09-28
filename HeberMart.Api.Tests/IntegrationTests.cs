using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;
using HeberMart.Api.Data;
using System.Net.Http;

public abstract class IntegrationTestBase 
    : IClassFixture<WebApplicationFactory<Program>>, IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> _factory;
    protected WebApplicationFactory<Program> _app = default!;
    protected PostgreSqlContainer _db = default!;
    protected HttpClient Client => _app.CreateClient();

    protected IntegrationTestBase(WebApplicationFactory<Program> factory) => _factory = factory;

    public async Task InitializeAsync()
    {
        // unique DB name per test class; for per-test isolation, create in test ctor instead
        _db = new PostgreSqlBuilder()
            .WithImage("postgres:16-alpine")
            .WithDatabase($"hebermart_test_{Guid.NewGuid():N}")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

        await _db.StartAsync();

        _app = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<HeberMartContext>>();
                services.RemoveAll(typeof(HeberMartContext));

                services.AddDbContext<HeberMartContext>(opt =>
                    opt.UseNpgsql(_db.GetConnectionString()));

                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<HeberMartContext>();

                // Create schema + minimal tables your endpoints need
                var ddl = """
                    create schema if not exists hebermart01;
                    set search_path = hebermart01, public;

                    create table if not exists item (
                        sku varchar(20) primary key,
                        item_name varchar(120) not null,
                        manufacturer varchar(120),
                        description text,
                        shelf_price numeric(12,2) not null,
                        tax_category_id int
                    );

                    create table if not exists purchase (
                        purchase_id varchar(20) primary key,
                        vendor_id int not null,
                        purchase_date date not null,
                        delivery_charge numeric(12,2) not null
                    );

                    create table if not exists purchase_item (
                        purchase_item_id serial primary key,
                        purchase_id varchar(20) not null references purchase(purchase_id) on delete cascade,
                        sku varchar(20) not null references item(sku),
                        qty int not null,
                        price_each numeric(12,2) not null
                    );

                    create table if not exists sale (
                        sale_id bigserial primary key,
                        sale_date date not null,
                        cashreg_id int not null,
                        employee_id int
                    );

                    create table if not exists sold_item (
                        sold_item_id bigserial primary key,
                        sale_id bigint not null references sale(sale_id) on delete cascade,
                        sku varchar(20) not null references item(sku),
                        qty int not null,
                        price_each numeric(12,2) not null,
                        sales_tax numeric(12,2) not null
                    );

                    create table if not exists inventory_adjustment (
                        adjustment_id bigserial primary key,
                        adjust_date date not null,
                        sku varchar(20) not null references item(sku),
                        adjustment_qty int not null,
                        comment text
                    );
                """;

                db.Database.ExecuteSqlRaw(ddl);
            });
        });
    }

    public async Task DisposeAsync() => await _db.StopAsync();
}
