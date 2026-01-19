namespace CalculatorApp.Console;

using CalculatorApp.Console.Models;

/// <summary>
/// Calculator implementation using Object-Oriented design.
/// Takes parameters as objects and returns result objects.
/// Implements Single Responsibility Principle.
/// </summary>
public class Calculator : ICalculator
{
    /// <summary>
    /// Adds two numbers.
    /// </summary>
    public IOperationResult Add(OperationParameters parameters)
    {
        try
        {
            if (parameters == null)
                return OperationResult.Failure("Parameters cannot be null");

            double result = parameters.FirstValue + parameters.SecondValue;
            return OperationResult.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult.Failure($"Addition failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Subtracts the second number from the first.
    /// </summary>
    public IOperationResult Subtract(OperationParameters parameters)
    {
        try
        {
            if (parameters == null)
                return OperationResult.Failure("Parameters cannot be null");

            double result = parameters.FirstValue - parameters.SecondValue;
            return OperationResult.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult.Failure($"Subtraction failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Multiplies two numbers.
    /// </summary>
    public IOperationResult Multiply(OperationParameters parameters)
    {
        try
        {
            if (parameters == null)
                return OperationResult.Failure("Parameters cannot be null");

            double result = parameters.FirstValue * parameters.SecondValue;
            return OperationResult.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult.Failure($"Multiplication failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Divides the first number by the second.
    /// </summary>
    public IOperationResult Divide(OperationParameters parameters)
    {
        try
        {
            if (parameters == null)
                return OperationResult.Failure("Parameters cannot be null");

            if (parameters.SecondValue == 0)
                return OperationResult.Failure("Division by zero is not allowed");

            double result = parameters.FirstValue / parameters.SecondValue;
            return OperationResult.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult.Failure($"Division failed: {ex.Message}");
        }
    }
}