public class Square : Shape
{
    private double _side;

    public Square(string color, double side) : base(color)
    {
        Shape newShape = new Shape("blue");
        _side = side;
    }

    public override double GetArea()
    {
        return _side * _side;
    }
}