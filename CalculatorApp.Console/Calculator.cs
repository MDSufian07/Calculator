namespace CalculatorApp.Console;

using CalculatorApp.Console.Models;

/// <summary>
/// Generic Calculator implementation using generics.
/// Uses Func<T1, T2, TResult> to support any binary operation.
/// </summary>
public class Calculator : ICalculator
{
    /// <summary>
    /// Generic operation executor for any binary operation.
    /// </summary>
    private IOperationResult ExecuteOperation(OperationParameters parameters, Func<double, double, double> operation, string operationName)
    {
        try
        {
            if (parameters == null)
                return OperationResult.Failure("Parameters cannot be null");

            double result = operation(parameters.FirstValue, parameters.SecondValue);
            return OperationResult.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult.Failure($"{operationName} failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Adds two numbers.
    /// </summary>
    public IOperationResult Add(OperationParameters parameters)
    {
        return ExecuteOperation(parameters, (a, b) => a + b, "Addition");
    }

    /// <summary>
    /// Subtracts the second number from the first.
    /// </summary>
    public IOperationResult Subtract(OperationParameters parameters)
    {
        return ExecuteOperation(parameters, (a, b) => a - b, "Subtraction");
    }

    /// <summary>
    /// Multiplies two numbers.
    /// </summary>
    public IOperationResult Multiply(OperationParameters parameters)
    {
        return ExecuteOperation(parameters, (a, b) => a * b, "Multiplication");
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

            return ExecuteOperation(parameters, (a, b) => a / b, "Division");
        }
        catch (Exception ex)
        {
            return OperationResult.Failure($"Division failed: {ex.Message}");
        }
    }
}