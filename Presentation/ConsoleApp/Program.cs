using Domain.Entities;
using Infrastructure.Data;
using Application.Services;

var repo = new ProductRepository();
var cartService = new CartService();
var discountService = new DiscountService();

Console.WriteLine("====================");
Console.WriteLine("Welcome to CLI Market.");
Console.Write("Insert your name: ");

string nameInput = Console.ReadLine()!;

Client client;

try
{
    client = new Client(nameInput);
}
catch
{
    Console.WriteLine("Invalid name.");
    return;
}

var cart = new Cart();

string continueX;

do
{
    Console.Clear();
    Console.WriteLine($"Hello, {client.Name}");
    Console.WriteLine("--- PRODUCTS ---");

    var products = repo.GetProducts();

    for(int i = 0; i < products.Count; i++)
    {
        Console.WriteLine($"{i + 1} - {products[i].Name} - $ {products[i].Price}");
    }

    Console.WriteLine("Select a product: ");
    var input = Console.ReadLine();

    if(!int.TryParse(input, out int choice) || choice < 1 || choice > products.Count)
    {
        Console.WriteLine("Invalid option");
        return;
    }

    var selectedProduct = products[choice - 1];

    cartService.Add(cart, selectedProduct);

    Console.Write("Add more? (y/n): ");
    continueX = Console.ReadLine()!.ToLower();

} while(continueX == "y");

Console.Clear();

Console.WriteLine("=== CART ===");

foreach (var item in cart.Items)
{
    Console.WriteLine($"{item.Product!.Name} x{item.Quantity} | $ {item.Total:F2}");
}

double total = cart.Total();

Console.WriteLine($"Total: $ {total:F2}");

Console.WriteLine("Want to apply coupon? (y/n)");
var useCoupon = Console.ReadLine();

if(useCoupon?.ToLower() == "y")
{
    var coupons = discountService.GetCoupons();

    for(int i = 0; i < coupons.Count; i++)
    {
        Console.WriteLine($"{i + 1} - {coupons[i]}%");
    }

    Console.Write("Choice: ");
    var couponInput = Console.ReadLine();

    if(int.TryParse(couponInput, out int idx) && idx >= 1 && idx <= coupons.Count)
    {
        int coupon = coupons[idx - 1];

        double newTotal = discountService.Apply(total, coupon);

        Console.WriteLine($"Coupon: {coupon}%");
        Console.WriteLine($"Total w/ discount: $ {newTotal:F2}");
    } else
    {
        Console.WriteLine($"Total without discount: $ {total:F2}");
    }


}
