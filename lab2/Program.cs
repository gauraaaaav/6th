using System;

class Shape
{
    public virtual double Area()
    {
        return 0;
    }
}

class Circle : Shape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double Area()
    {
        return Math.PI * radius * radius;
    }
}

class Rectangle : Shape
{
    private double length;
    private double width;

    public Rectangle(double length, double width)
    {
        this.length = length;
        this.width = width;
    }

    public override double Area()
    {
        return length * width;
    }
}

class Program
{
    static void Main()
    {
        Shape shape;

        shape = new Circle(5);
        Console.WriteLine("Area of Circle: " + shape.Area());

        shape = new Rectangle(10, 5);
        Console.WriteLine("Area of Rectangle: " + shape.Area());

        Console.ReadLine();
    }
}