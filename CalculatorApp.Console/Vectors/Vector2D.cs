namespace CalculatorApp.Console.Vectors;

public class Vector2D : IVector2
{
    public double X { get; }
    public double Y { get; }

    public Vector2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double Magnitude()
    {
        return Math.Sqrt(X * X + Y * Y);
    }

    public double Dot(IVector2 other)
    {
        return X * other.X + Y * other.Y;
    }

    public static Vector2D operator +(Vector2D a, Vector2D b)
        => new(a.X + b.X, a.Y + b.Y);

    public static Vector2D operator -(Vector2D a, Vector2D b)
        => new(a.X - b.X, a.Y - b.Y);
}