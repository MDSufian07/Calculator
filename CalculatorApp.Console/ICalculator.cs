namespace CalculatorApp.Console;

using CalculatorApp.Console.Models;

/// <summary>
/// Defines the contract for calculator operations.
/// Updated to use object-oriented parameter and result objects.
/// </summary>
public interface ICalculator
{
    /// <summary>
    /// Adds two numbers.
    /// </summary>
    IOperationResult Add(OperationParameters parameters);

    /// <summary>
    /// Subtracts the second number from the first.
    /// </summary>
    IOperationResult Subtract(OperationParameters parameters);

    /// <summary>
    /// Multiplies two numbers.
    /// </summary>
    IOperationResult Multiply(OperationParameters parameters);

    /// <summary>
    /// Divides the first number by the second.
    /// </summary>
    IOperationResult Divide(OperationParameters parameters);
}