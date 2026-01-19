namespace CalculatorApp.Console;

/// <summary>
/// Defines the contract for basic arithmetic operations.
/// Following Interface Segregation Principle - focused interface.
/// </summary>
public interface ICalculator
{
    /// <summary>
    /// Adds two numbers.
    /// </summary>
    double Add(double a, double b);

    /// <summary>
    /// Subtracts the second number from the first.
    /// </summary>
    double Subtract(double a, double b);

    /// <summary>
    /// Multiplies two numbers.
    /// </summary>
    double Multiply(double a, double b);

    /// <summary>
    /// Divides the first number by the second.
    /// </summary>
    /// <exception cref="DivideByZeroException">Thrown when attempting to divide by zero.</exception>
    double Divide(double a, double b);
}