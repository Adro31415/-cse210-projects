using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>(){};

        Square square2 = new Square("Purple", 10);
        Rectangle rectangle2 = new Rectangle("Gold", 50, 10);
        Circle circle2 = new Circle("Silver" , 3.14);

        shapes.Add(square2);
        shapes.Add(rectangle2);
        shapes.Add(circle2);

        foreach (Shape a in shapes)
        {
            Console.WriteLine(a.GetColor());
            Console.WriteLine(a.GetArea());
        }
    }
}