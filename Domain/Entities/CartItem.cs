namespace Domain.Entities;
//
public class CartItem
{
    public Product? Product {get; set;}
    public short Quantity {get; set;}

    public double Total => Product!.Price * Quantity;
}