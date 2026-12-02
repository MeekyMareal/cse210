using System;
using System.Drawing;
namespace Shapes;

class Program
{
    static void Main(string[] args)
    {

        List<Shapes> shapes = new List<Shapes>();
        Squares s = new Squares("red", 14.3);
        // Console.WriteLine($"{s.GetArea()}");
        // Console.WriteLine($"{s.GetColor()}");
        // Console.WriteLine(">>>>><<<<<");
        Rectangle r = new Rectangle("Blue", 33.5, 12.4);
        // Console.WriteLine($"{r.GetArea()}");
        // Console.WriteLine($"{r.GetColor()}");
        // Console.WriteLine(">>>>><<<<<");
        Circle c = new Circle("Orange", 5.4);
        // Console.WriteLine($"{c.GetArea()}");
        // Console.WriteLine($"{c.GetColor()}");

        shapes.Add(s);
        shapes.Add(r);
        shapes.Add(c);

        foreach (Shapes shapes1 in shapes)
        {
            string color = shapes1.GetColor();
            double area = shapes1.GetArea();

            Console.WriteLine($"{color} -- {area}");
        }
    }
}
