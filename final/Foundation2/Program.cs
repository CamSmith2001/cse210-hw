using System;

class Program
{
    static void Main(string[] args)
    {
        Address a1 = new Address("123 Pioneer St", "Cookeville", "TN", "", "USA");
        Address a2 = new Address("321 Hippie Ave", "Thunder Bay", "", "Ontario", "Canada");

        List<Product> p1 =
        [
            new Product("Stanley Cup", 1, 20, 1),
            new Product("Pokemon Shirt", 2, 35, 2),
            new Product("Taylor Swift Cardigan", 3, 80, 1)
        ];

        List<Product> p2 =
        [
            new Product("Hunger Games", 1, 12, 1),
            new Product("Sunrise on the Reaping", 5, 20, 1),
            new Product("MockingJay", 3, 30, 1)
        ];

        Customer c1 = new Customer("Luke Skywalker", a1);
        Customer c2 = new Customer("Mara Jade Skywalker", a2);

        Order o1 = new Order(p1, c1);
        Order o2 = new Order(p2, c2);
    
        Console.WriteLine($"Packing Label: {o1.GetPackingLabel()}");
        Console.WriteLine($"Shipping Label: {o1.GetShippingLabel()}");
        Console.WriteLine($"Total Cost: ${o1.GetTotalCost()}");

        Console.WriteLine();

        Console.WriteLine($"Packing Label: {o2.GetPackingLabel()}");
        Console.WriteLine($"Shipping Label: {o2.GetShippingLabel()}");
        Console.WriteLine($"Total Cost: ${o2.GetTotalCost()}");

    }
}