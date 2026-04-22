namespace Application.Services;

public class DiscountService
{
    public List<int> GetCoupons()
    {
        return new List<int> {5, 10, 15, 20, 30}
                .OrderBy(x => x)
                .ToList();
    }

    public double Apply(double total, int percentage)
    {
        double discount = (total * percentage) / 100;
        return total - discount;
    }
}