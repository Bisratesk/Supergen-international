
using Microsoft.EntityFrameworkCore;
using Sportswear.API.Data;
using Sportswear.API.Models;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Allow the Angular frontend to communicate with this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Register SQL Server database
builder.Services.AddDbContext<SportswearDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Seed database with categories and sample products
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<SportswearDbContext>();

    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new Category
            {
                Name = "Home Kits",
                Description = "Official home football kits"
            },
            new Category
            {
                Name = "Away Kits",
                Description = "Official away football kits"
            },
            new Category
            {
                Name = "Training Kits",
                Description = "Football training uniforms"
            },
            new Category
            {
                Name = "Training Gear",
                Description = "Training clothing and accessories"
            },
            new Category
            {
                Name = "Match Equipment",
                Description = "Equipment used during football matches"
            }
        );

        context.SaveChanges();
    }

    if (!context.Products.Any())
    {
        var categories = context.Categories.ToList();
        var products = new List<Product>();

        foreach (var category in categories)
        {
            products.AddRange(new[]
            {
                new Product
                {
                    Name = $"Premium {category.Name} - Option 1",
                    Description = $"High-quality {category.Name} collection.",
                    ImageUrl = "https://placehold.co/400x400?text=Product+1",
                    CategoryId = category.Id
                },
                new Product
                {
                    Name = $"Classic {category.Name} - Option 2",
                    Description = $"Classic design from our {category.Name} collection.",
                    ImageUrl = "https://placehold.co/400x400?text=Product+2",
                    CategoryId = category.Id
                },
                new Product
                {
                    Name = $"Professional {category.Name} - Option 3",
                    Description = $"Professional-grade {category.Name} product.",
                    ImageUrl = "https://placehold.co/400x400?text=Product+3",
                    CategoryId = category.Id
                },
                new Product
                {
                    Name = $"Standard {category.Name} - Option 4",
                    Description = $"Comfortable and durable {category.Name} product.",
                    ImageUrl = "https://placehold.co/400x400?text=Product+4",
                    CategoryId = category.Id
                }
            });
        }

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AngularApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
