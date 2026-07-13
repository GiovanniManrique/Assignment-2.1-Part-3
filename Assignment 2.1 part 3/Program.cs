Console.WriteLine("Shape Area Calculator");
Console.WriteLine("1. Circle");
Console.WriteLine("2. Square");
Console.Write("Select a shape: ");

int choice = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the shape ID: ");
int id = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the shape name: ");
string name = Console.ReadLine() ?? "";

Console.Write("Enter the shape color: ");
string color = Console.ReadLine() ?? "";

Shape shape;

if (choice == 1)
{
    Console.Write("Enter the radius of the circle: ");
    double radius = Convert.ToDouble(Console.ReadLine());

    shape = new Circle
    {
        Id = id,
        Name = name,
        Color = color,
        Radius = radius
    };
}
else if (choice == 2)
{
    Console.Write("Enter the side length of the square: ");
    double side = Convert.ToDouble(Console.ReadLine());

    shape = new Square
    {
        Id = id,
        Name = name,
        Color = color,
        Side = side
    };
}
else
{
    Console.WriteLine("Invalid selection.");
    return;
}

Console.WriteLine();
Console.WriteLine("Shape Information");
Console.WriteLine($"ID: {shape.Id}");
Console.WriteLine($"Name: {shape.Name}");
Console.WriteLine($"Color: {shape.Color}");
Console.WriteLine($"Area: {shape.CalculateArea():F2}");


// Abstract base class
public abstract class Shape
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Color { get; set; } = "";

    public abstract double CalculateArea();
}


// Circle inherits from Shape
public class Circle : Shape
{
    public double Radius { get; set; }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}


// Square inherits from Shape
public class Square : Shape
{
    public double Side { get; set; }

    public override double CalculateArea()
    {
        return Side * Side;
    }
}