using System;

class Program
{
    static void Main(string[] args)
    {
        Address a1 = new Address("123 Pioneer St", "Red Wing", "MN", 55066);
        Address a2 = new Address("321 Hippie Ave", "Cookeville", "TN", 38501);
        Address a3 = new Address("3200 Mount Vernon Memorial Highway", "Mount Vernon", "VA", 22121);


        Lecture l1 = new Lecture("This is what happens when you reply to spam email | TED Talk", "Watch James Veitch mess with scammers", "12/16/2026", "4:00 PM MST", a1, "Lecture", "James Veitch", 1000);
        Reception r1 = new Reception("The wedding of Luke Skywalker and Mara Jade", "You are invited to join Luke and Mara on their special day!", "2/16/2000", "8:00 AM", a2, "Reception", true);
        Gathering g1 = new Gathering("Reenactment of George Washington getting new teeth", "Watch a live reenactment of George Washington getting his dentures", "2/22/2026", "10:00 AM", a3, "Gathering", "Sunny");

        Console.WriteLine(l1.GetStandardDetails());
        Console.WriteLine();
        Console.WriteLine(l1.GetFullDetails());
        Console.WriteLine();
        Console.WriteLine(l1.GetShortDescription());

        Console.WriteLine();

        Console.WriteLine(r1.GetStandardDetails());
        Console.WriteLine();
        Console.WriteLine(r1.GetFullDetails());
        Console.WriteLine();
        Console.WriteLine(r1.GetShortDescription());

        Console.WriteLine();

        Console.WriteLine(g1.GetStandardDetails());
        Console.WriteLine();
        Console.WriteLine(g1.GetFullDetails());
        Console.WriteLine();
        Console.WriteLine(g1.GetShortDescription());
    }
}