using System;

namespace Home;

public abstract class Shape
{
    protected Location _c;

    public Shape(Location c)
    {
        _c = c;
    }

    public abstract double Area();
    public abstract double Perimeter();

    public override string ToString()
    {
        return $"Center: {_c}";
    }
}