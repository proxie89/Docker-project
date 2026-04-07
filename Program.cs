using DockerDemo.Data;
using DockerDemo.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("Server=db;Database=TestDb;User Id=sa;Password=YourStrong!Password123;TrustServerCertificate=True;"));
builder.Services.AddScoped<IItemRepository, ItemRepository>();
var app = builder.Build();

app.MapPost("/items", async (Item item, IItemRepository repo) =>
{
   var created = await repo.AddAsync(item);
    return Results.Created($"/items/{created.Id}", created);
});

app.MapGet("/items", async (IItemRepository repo) =>
{
    return Results.Ok(await repo.GetAllAsync());
});

app.MapGet("/items/{id}", async (int id, IItemRepository repo) =>
{
   var item = await repo.GetByIdAsync(id);

    return item is not null
        ? Results.Ok(item)
        : Results.NotFound();
});

app.MapPut("/items/{id}", async (int id, Item updatedItem, IItemRepository repo) =>
{
     var success = await repo.UpdateAsync(id, updatedItem);
    return success ? Results.NoContent() : Results.NotFound();
    
});

app.MapDelete("/items/{id}", async (int id, IItemRepository repo) =>
{
  var success = await repo.DeleteAsync(id);
    return success ? Results.NoContent() : Results.NotFound();
    
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run("http://0.0.0.0:80");
