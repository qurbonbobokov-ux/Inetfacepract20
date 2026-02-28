using System;

namespace Home;

public class Circle : Shape
{
    protected double _radius;

    public Circle(Location c, double radius)
        : base(c)
    {
        _radius = radius;
    }

    public override double Area()
    {
        return Math.PI * _radius * _radius;
    }

    public override double Perimeter()
    {
        return 2 * Math.PI * _radius;
    }
}
