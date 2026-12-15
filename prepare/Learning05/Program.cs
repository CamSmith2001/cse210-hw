using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes =
        [
            new Square("blue", 4), 
            new Rectangle("red", 2, 3),
            new Circle("yellow", 5)
        ];

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"The {shape.GetColor()} shape has an area of {shape.GetArea()}.\n");
        }
    }
}