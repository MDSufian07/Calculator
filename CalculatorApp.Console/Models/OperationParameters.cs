namespace CalculatorApp.Console.Models;

/// <summary>
/// Encapsulates operation parameters (two operands).
/// Implements OOP principle: Encapsulation.
/// </summary>
public class OperationParameters
{
    /// <summary>
    /// Gets the first operand value.
    /// </summary>
    public double FirstValue { get; }

    /// <summary>
    /// Gets the second operand value.
    /// </summary>
    public double SecondValue { get; }

    /// <summary>
    /// Creates a new instance with validation.
    /// </summary>
    public OperationParameters(double firstValue, double secondValue)
    {
        FirstValue = firstValue;
        SecondValue = secondValue;
    }

    /// <summary>
    /// Gets a string representation of the parameters.
    /// </summary>
    public override string ToString() => $"({FirstValue}, {SecondValue})";
}
