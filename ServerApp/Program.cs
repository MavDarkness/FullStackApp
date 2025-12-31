using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();
builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseCors(policy =>
{
    policy.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod();
});

app.MapGet("/api/productlist", (IMemoryCache cache) =>
{
    const string cacheKey = "productlist";
    if (!cache.TryGetValue(cacheKey, out object[] products))
    {
        Console.WriteLine("Writing to cache...");
        products = new[] {
            new { Id = 1, Name = "Laptop", Price = 1200.50, Stock = 25, Category = new { Id = 101, Name = "Electronics" } },
            new { Id = 2, Name = "Headphones", Price = 50.00, Stock = 100, Category = new { Id = 102, Name = "Accessories" } }
        };

        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
            .SetSlidingExpiration(TimeSpan.FromMinutes(2));

        cache.Set(cacheKey, products, cacheOptions);
    }

    Console.WriteLine("Pulling from cache");
    return products;
});



app.Run();