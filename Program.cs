using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Entities;

var builder = WebApplication.CreateBuilder(args);

// 1. Настройка Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Настройка PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// === ЧТЕНИЕ (GET) ===
#pragma warning disable ASPDEPR002 // Тип или член устарел
app.MapGet("/products", async (AppDbContext context) =>
{
    return await context.Products.ToListAsync();
})
.WithName("GetAllProducts")
.WithOpenApi();
#pragma warning restore ASPDEPR002 // Тип или член устарел

// === СОЗДАНИЕ (POST) ===
#pragma warning disable ASPDEPR002 // Тип или член устарел
app.MapPost("/products", async (Product product, AppDbContext context) =>
{
    context.Products.Add(product);
    await context.SaveChangesAsync();
    return Results.Created($"/products/{product.Id}", product);
})
.WithName("CreateProduct")
.WithOpenApi();
#pragma warning restore ASPDEPR002 // Тип или член устарел

app.Run();
public partial class Program { }