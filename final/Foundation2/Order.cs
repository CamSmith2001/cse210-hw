public class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
    }

    public float GetTotalCost()
    {
        float totalCost = GetShippingCost();

        foreach (Product product in _products)
        {
            totalCost += product.GetProductCost();
        }

        return totalCost;
    }

    public string GetPackingLabel()
    {
        string label = "";

        foreach (Product product in _products)
        {
            label += $"{product.GetProductName()} ID: {product.GetProductId()}\n";
        }

        return label;
    }

    public string GetShippingLabel()
    {
        return $"{_customer.GetName()}\n{_customer.GetAddress()}";
    }

    public int GetShippingCost()
    {
        if (_customer.IsInUSA())
        {
            return 5;
        }

        else
        {
            return 35;
        }
    }
}