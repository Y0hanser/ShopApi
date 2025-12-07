namespace ShopApi.Entities;

public class Product
{
    public int Id { get; set; } // Первичный ключ
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}