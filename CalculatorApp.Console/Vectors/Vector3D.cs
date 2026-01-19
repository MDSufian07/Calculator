namespace CalculatorApp.Console.Vectors;

/// <summary>
/// Represents a 3D vector with common vector operations.
/// Implements IVector3 interface following LSP (Liskov Substitution Principle).
/// </summary>
public class Vector3D : IVector3
{
    public double X { get; }
    public double Y { get; }
    public double Z { get; }

    public Vector3D(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    /// <summary>
    /// Calculates the magnitude (length) of the vector.
    /// </summary>
    public double Magnitude()
    {
        return Math.Sqrt(X * X + Y * Y + Z * Z);
    }

    /// <summary>
    /// Calculates the Euclidean distance between two vectors.
    /// </summary>
    public double Distance(IVector other)
    {
        if (other is not IVector3 vector3D)
            throw new ArgumentException("Can only calculate distance to another 3D vector", nameof(other));

        double dx = X - vector3D.X;
        double dy = Y - vector3D.Y;
        double dz = Z - vector3D.Z;
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    /// <summary>
    /// Returns a normalized vector (unit length) in the same direction.
    /// </summary>
    public IVector Normalize()
    {
        double mag = Magnitude();
        if (mag == 0)
            throw new InvalidOperationException("Cannot normalize a zero vector");

        return new Vector3D(X / mag, Y / mag, Z / mag);
    }

    /// <summary>
    /// Calculates the dot product with another 3D vector.
    /// </summary>
    public double Dot(IVector3 other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other));

        return X * other.X + Y * other.Y + Z * other.Z;
    }

    /// <summary>
    /// Calculates the cross product with another 3D vector.
    /// Returns a new vector perpendicular to both input vectors.
    /// </summary>
    public IVector3 Cross(IVector3 other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other));

        double x = Y * other.Z - Z * other.Y;
        double y = Z * other.X - X * other.Z;
        double z = X * other.Y - Y * other.X;

        return new Vector3D(x, y, z);
    }

    public static Vector3D operator +(Vector3D a, Vector3D b)
    {
        if (a == null || b == null)
            throw new ArgumentNullException(a == null ? nameof(a) : nameof(b));

        return new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    }

    public static Vector3D operator -(Vector3D a, Vector3D b)
    {
        if (a == null || b == null)
            throw new ArgumentNullException(a == null ? nameof(a) : nameof(b));

        return new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    }

    /// <summary>
    /// Scalar multiplication operator.
    /// </summary>
    public static Vector3D operator *(Vector3D v, double scalar)
    {
        if (v == null)
            throw new ArgumentNullException(nameof(v));

        return new(v.X * scalar, v.Y * scalar, v.Z * scalar);
    }

    /// <summary>
    /// Scalar multiplication operator (reversed operands).
    /// </summary>
    public static Vector3D operator *(double scalar, Vector3D v)
    {
        return v * scalar;
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector3D vector && 
               X == vector.X && 
               Y == vector.Y && 
               Z == vector.Z;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z);
    }

    public override string ToString()
    {
        return $"({X}, {Y}, {Z})";
    }
}