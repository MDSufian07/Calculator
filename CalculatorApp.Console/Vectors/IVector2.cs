namespace CalculatorApp.Console.Vectors;

public interface IVector2
{
    double X { get; }
    double Y { get; }

    double Magnitude();
    double Dot(IVector2 other);
}