namespace Domain.Entities;

public class Cart
{
    public List<CartItem> Items {get; set;} = new();

    public void AddProduct(Product product)
    {
        var item = Items.FirstOrDefault(x => x.Product!.Name == product.Name);

        if(item == null)
        {
            Items.Add(new CartItem
            {
               Product = product,
               Quantity = 1 
            });
        }
        else
        {
            item.Quantity++;
        }
    }

    public double Total()
    {
        return Items.Sum(x => x.Total);
    }
}