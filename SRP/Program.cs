using Microsoft.EntityFrameworkCore;
using SRP.Application.Commands.CreateProduct;
using SRP.Application.Interfaces;
using SRP.Infrastructure.Persistence;
using SRP.Infrastructure.Repositories;
using SRP.Infrastructure.Services;
using SRP.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ProductDBConnection")));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddHttpClient<IDiscountServices, DiscountServices>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["DiscountService:Url"]);
});
builder.Services.AddMemoryCache();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateProductHandler).Assembly));
builder.Services.AddHostedService<ProductStatusCacheService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseRequestTimeLogging();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ProductDbContext>();

    dbContext.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();