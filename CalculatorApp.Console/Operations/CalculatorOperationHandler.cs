using CalculatorApp.Console.Abstractions;
using CalculatorApp.Console.Models;

namespace CalculatorApp.Console.Operations;

/// <summary>
/// Handles calculator operations with dependency injection.
/// Uses object-oriented parameter and result objects.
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
            // Create parameter object
            var parameters = new OperationParameters(a, b);

            // Call calculator with object parameter
            IOperationResult result = op switch
            {
                '+' => _calculator.Add(parameters),
                '-' => _calculator.Subtract(parameters),
                '*' => _calculator.Multiply(parameters),
                '/' => _calculator.Divide(parameters),
                _ => OperationResult.Failure($"Invalid operator: {op}")
            };

            // Display result object
            _output.WriteLine(result.ToDisplayString());
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Error: {ex.Message}");
        }
    }
}
