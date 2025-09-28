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
        });
    });

   
    using var scope = _app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<HeberMartContext>();

    var ddl = """
        create schema if not exists hebermart01;

        create table if not exists hebermart01.cash_register (
          cashreg_id varchar(20) primary key
        );

        create table if not exists hebermart01.employee (
          employee_id int primary key,
          full_name varchar(120) not null
        );

        create table if not exists hebermart01.tax_category (
          tax_category_id int primary key,
          name varchar(120) not null,
          tax_rate numeric(12,2) not null
        );

        create table if not exists hebermart01.item (
          sku varchar(20) primary key,
          item_name varchar(120) not null,
          manufacturer varchar(120),
          description text,
          shelf_price numeric(12,2) not null,
          tax_category_id int references hebermart01.tax_category(tax_category_id)
        );

        create table if not exists hebermart01.purchase (
          purchase_id varchar(20) primary key,
          vendor_id int not null,
          purchase_date date not null,
          delivery_charge numeric(12,2) not null
        );

        create table if not exists hebermart01.purchase_item (
          purchase_item_id serial primary key,
          purchase_id varchar(20) not null references hebermart01.purchase(purchase_id) on delete cascade,
          sku varchar(20) not null references hebermart01.item(sku),
          qty int not null,
          price_each numeric(12,2) not null
        );

        create table if not exists hebermart01.sale (
          sale_id bigserial primary key,
          sale_date date not null,
          cashreg_id varchar(20) not null references hebermart01.cash_register(cashreg_id),
          employee_id int references hebermart01.employee(employee_id)
        );

        create table if not exists hebermart01.sold_item (
          sold_item_id bigserial primary key,
          sale_id bigint not null references hebermart01.sale(sale_id) on delete cascade,
          sku varchar(20) not null references hebermart01.item(sku),
          qty int not null,
          price_each numeric(12,2) not null,
          sales_tax numeric(12,2) not null
        );

        create table if not exists hebermart01.inventory_adjustment (
          adjustment_id bigserial primary key,
          adjust_date date not null,
          sku varchar(20) not null references hebermart01.item(sku),
          adjustment_qty int not null,
          comment text
        );

        truncate table hebermart01.sold_item restart identity cascade;
        truncate table hebermart01.sale restart identity cascade;
        truncate table hebermart01.purchase_item restart identity cascade;
        truncate table hebermart01.purchase restart identity cascade;
        truncate table hebermart01.inventory_adjustment restart identity cascade;

        insert into hebermart01.cash_register (cashreg_id) values ('Reg12')
        on conflict (cashreg_id) do nothing;

        insert into hebermart01.employee (employee_id, full_name) values (3, 'Test Employee')
        on conflict (employee_id) do nothing;

        insert into hebermart01.tax_category (tax_category_id, name, tax_rate)
        values (1, 'Default', 0.07)
        on conflict (tax_category_id) do nothing;

        insert into hebermart01.item (sku, item_name, manufacturer, description, shelf_price, tax_category_id)
        values ('SKU-3001', 'Snack', '', '', 1.20, 1)
        on conflict (sku) do nothing;

    """;

    await db.Database.ExecuteSqlRawAsync(ddl);
}


    public async Task DisposeAsync() => await _db.StopAsync();
}
