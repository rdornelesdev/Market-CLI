using Domain.Entities;

namespace Infrastructure.Data;

public class ProductRepository
{
    public List<Product> GetProducts()
    {
        return new List<Product>
        {
            new Product { Name = "Banana", Price = 2.49 },
            new Product { Name = "Pêra", Price = 1.79 },
            new Product { Name = "Arroz", Price = 9.90 },
            new Product { Name = "Leite", Price = 7.99 },
            new Product { Name = "Chocolate", Price = 12.49 }
        };
    }
}