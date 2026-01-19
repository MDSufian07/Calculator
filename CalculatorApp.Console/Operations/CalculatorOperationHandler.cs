using CalculatorApp.Console.Abstractions;

namespace CalculatorApp.Console.Operations;

/// <summary>
/// Handles calculator operations with dependency injection.
/// Follows Single Responsibility Principle - only handles calculator logic.
/// </summary>
public class CalculatorOperationHandler : ICalculatorOperationHandler
{
    private readonly ICalculator _calculator;
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;

    public CalculatorOperationHandler(ICalculator calculator, IConsoleInput input, IConsoleOutput output)
    {
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public void Execute()
    {
        _output.WriteLine("\n--- Calculator ---");

        double a = _input.ReadNumber("Enter first number: ");
        double b = _input.ReadNumber("Enter second number: ");

        _output.Write("Choose operation (+, -, *, /): ");
        char op = _input.ReadCharacter("");
        _output.WriteLine("");

        try
        {
            double result = op switch
            {
                '+' => _calculator.Add(a, b),
                '-' => _calculator.Subtract(a, b),
                '*' => _calculator.Multiply(a, b),
                '/' => _calculator.Divide(a, b),
                _ => throw new InvalidOperationException($"Invalid operator: {op}")
            };

            _output.WriteLine($"Result: {result}");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Error: {ex.Message}");
        }
    }
}
