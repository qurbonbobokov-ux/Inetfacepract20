using System;

namespace Home;

public class Rectangle : Shape
{
    protected double _side1;
    protected double _side2;

    public Rectangle(Location c, double side1, double side2)
        : base(c)
    {
        _side1 = side1;
        _side2 = side2;
    }

    public override double Area()
    {
        return _side1 * _side2;
    }

    public override double Perimeter()
    {
        return 2 * (_side1 + _side2);
    }
}
