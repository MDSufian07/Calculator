namespace CalculatorApp.Console.Vectors;

/// <summary>
/// Represents a 2D vector with common vector operations.
/// Implements IVector2 interface following LSP (Liskov Substitution Principle).
/// </summary>
public class Vector2D : IVector2
{
    public double X { get; }
    public double Y { get; }

    public Vector2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Calculates the magnitude (length) of the vector.
    /// </summary>
    public double Magnitude()
    {
        return Math.Sqrt(X * X + Y * Y);
    }

    /// <summary>
    /// Calculates the Euclidean distance between two vectors.
    /// </summary>
    public double Distance(IVector other)
    {
        if (other is not IVector2 vector2D)
            throw new ArgumentException("Can only calculate distance to another 2D vector", nameof(other));

        double dx = X - vector2D.X;
        double dy = Y - vector2D.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>
    /// Returns a normalized vector (unit length) in the same direction.
    /// </summary>
    public IVector Normalize()
    {
        double mag = Magnitude();
        if (mag == 0)
            throw new InvalidOperationException("Cannot normalize a zero vector");

        return new Vector2D(X / mag, Y / mag);
    }

    /// <summary>
    /// Calculates the dot product with another 2D vector.
    /// </summary>
    public double Dot(IVector2 other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other));

        return X * other.X + Y * other.Y;
    }

    public static Vector2D operator +(Vector2D a, Vector2D b)
    {
        if (a == null || b == null)
            throw new ArgumentNullException(a == null ? nameof(a) : nameof(b));

        return new(a.X + b.X, a.Y + b.Y);
    }

    public static Vector2D operator -(Vector2D a, Vector2D b)
    {
        if (a == null || b == null)
            throw new ArgumentNullException(a == null ? nameof(a) : nameof(b));

        return new(a.X - b.X, a.Y - b.Y);
    }

    /// <summary>
    /// Scalar multiplication operator.
    /// </summary>
    public static Vector2D operator *(Vector2D v, double scalar)
    {
        if (v == null)
            throw new ArgumentNullException(nameof(v));

        return new(v.X * scalar, v.Y * scalar);
    }

    /// <summary>
    /// Scalar multiplication operator (reversed operands).
    /// </summary>
    public static Vector2D operator *(double scalar, Vector2D v)
    {
        return v * scalar;
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector2D vector && 
               X == vector.X && 
               Y == vector.Y;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}