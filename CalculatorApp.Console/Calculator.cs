namespace CalculatorApp.Console;

/// <summary>
/// Calculator implementation following Single Responsibility Principle.
/// Implements only basic arithmetic operations.
/// </summary>
public class Calculator : ICalculator
{
    /// <summary>
    /// Adds two numbers.
    /// </summary>
    public double Add(double a, double b) => a + b;

    /// <summary>
    /// Subtracts the second number from the first.
    /// </summary>
    public double Subtract(double a, double b) => a - b;

    /// <summary>
    /// Multiplies two numbers.
    /// </summary>
    public double Multiply(double a, double b) => a * b;

    /// <summary>
    /// Divides the first number by the second.
    /// </summary>
    /// <exception cref="DivideByZeroException">Thrown when attempting to divide by zero.</exception>
    public double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Division by zero is not allowed.");

        return a / b;
    }
}