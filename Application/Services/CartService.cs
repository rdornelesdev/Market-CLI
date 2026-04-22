using Domain.Entities;

namespace Application.Services;

public class CartService
{
    public void Add(Cart cart, Product product)
    {
        cart.AddProduct(product);
    }
}