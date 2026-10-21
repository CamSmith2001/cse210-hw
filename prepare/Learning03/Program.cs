using System;

class Program
{
    static void Main(string[] args)
    {
        Fraction fraction1 = new Fraction();
        Fraction fraction2 = new Fraction(5);
        Fraction fraction3 = new Fraction(3, 4);
        Fraction fraction4 = new Fraction(1, 3);
        
        Console.WriteLine(fraction1.GetFractionString());
        Console.WriteLine(fraction1.GetDecimalValue());

        Console.WriteLine(fraction2.GetFractionString());
        Console.WriteLine(fraction2.GetDecimalValue());

        Console.WriteLine(fraction3.GetFractionString());
        Console.WriteLine(fraction3.GetDecimalValue());

        Console.WriteLine(fraction4.GetFractionString());
        Console.WriteLine(fraction4.GetDecimalValue());

        Fraction fraction5 = new Fraction();
        Random rnd = new Random();

        for (int i = 0; i < 20; i++)
        {
            int rndTop = rnd.Next(1, 11);
            int rndBtm = rnd.Next(1, 11);

            fraction5.SetTop(rndTop);
            fraction5.SetBottom(rndBtm);

            Console.WriteLine($"Fraction {i + 1}: string: {fraction5.GetFractionString()} Number: {fraction5.GetDecimalValue()}");
        }
    }
}