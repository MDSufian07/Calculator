namespace CalculatorApp.Console.Models;

/// <summary>
/// Encapsulates operation result (success, value, or error).
/// Implements OOP principle: Encapsulation.
/// </summary>
public interface IOperationResult
{
    /// <summary>
    /// Gets whether the operation was successful.
    /// </summary>
    bool IsSuccess { get; }

    /// <summary>
    /// Gets the result value (if successful).
    /// </summary>
    double? Value { get; }

    /// <summary>
    /// Gets the error message (if failed).
    /// </summary>
    string? ErrorMessage { get; }

    /// <summary>
    /// Gets a formatted display string.
    /// </summary>
    string ToDisplayString();
}

/// <summary>
/// Concrete implementation of operation result.
/// Uses factory pattern for construction.
/// </summary>
public class OperationResult : IOperationResult
{
    public bool IsSuccess { get; private set; }
    public double? Value { get; private set; }
    public string? ErrorMessage { get; private set; }

    private OperationResult() { }

    /// <summary>
    /// Creates a successful operation result.
    /// </summary>
    public static IOperationResult Success(double value)
    {
        return new OperationResult
        {
            IsSuccess = true,
            Value = value,
            ErrorMessage = null
        };
    }

    /// <summary>
    /// Creates a failed operation result.
    /// </summary>
    public static IOperationResult Failure(string errorMessage)
    {
        return new OperationResult
        {
            IsSuccess = false,
            Value = null,
            ErrorMessage = errorMessage
        };
    }

    public string ToDisplayString()
    {
        return IsSuccess
            ? $"Result: {Value}"
            : $"Error: {ErrorMessage}";
    }

    public override string ToString() => ToDisplayString();
}
