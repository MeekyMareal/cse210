using System;
namespace Shapes;

public class Squares : Shapes
{
    private double _side;

    public Squares(string color, double side)
    : base(color)
    {
        _side = side;
    }

    public override double GetArea()
    {
        return _side * _side;
    }
}