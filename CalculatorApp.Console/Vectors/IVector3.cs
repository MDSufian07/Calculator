namespace CalculatorApp.Console.Vectors;

public interface IVector3
{
    double X { get; }
    double Y { get; }
    double Z { get; }

    double Magnitude();
    double Dot(IVector3 other);
}