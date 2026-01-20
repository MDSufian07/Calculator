using CalculatorApp.Console.Abstractions;
using CalculatorApp.Console.Models;

namespace CalculatorApp.Console.Operations;

/// <summary>
/// Uses a dictionary of operations to support any binary operation dynamically.
/// </summary>
public class CalculatorOperationHandler : ICalculatorOperationHandler
{
    private readonly ICalculator _calculator;
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;
    private readonly Dictionary<char, Func<OperationParameters, IOperationResult>> _operations;

    public CalculatorOperationHandler(ICalculator calculator, IConsoleInput input, IConsoleOutput output)
    {
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _output = output ?? throw new ArgumentNullException(nameof(output));

        // Initialize operation dictionary - can be extended without modifying this class
        _operations = new Dictionary<char, Func<OperationParameters, IOperationResult>>
        {
            { '+', _calculator.Add },
            { '-', _calculator.Subtract },
            { '*', _calculator.Multiply },
            { '/', _calculator.Divide }
        };
    }

    /// <summary>
    /// Adds a custom operation to the handler.
    /// </summary>
    public void AddOperation(char symbol, Func<OperationParameters, IOperationResult> operation)
    {
        if (operation == null)
            throw new ArgumentNullException(nameof(operation));

        _operations[symbol] = operation;
    }

    public void Execute()
    {
        _output.WriteLine("\n--- Calculator ---");

        double a = _input.ReadNumber("Enter first number: ");
        double b = _input.ReadNumber("Enter second number: ");

        _output.Write("Choose operation (");
        _output.Write(string.Join(", ", _operations.Keys));
        _output.WriteLine("): ");
        
        char op = _input.ReadCharacter("");
        _output.WriteLine("");

        try
        {
            // Create parameter object
            var parameters = new OperationParameters(a, b);

            // Execute operation from dictionary
            if (_operations.TryGetValue(op, out var operation))
            {
                IOperationResult result = operation(parameters);
                _output.WriteLine(result.ToDisplayString());
            }
            else
            {
                _output.WriteLine($"✗ Invalid operator: {op}");
            }
        }
        catch (Exception ex)
        {
            _output.WriteLine($"✗ Error: {ex.Message}");
        }
    }
}
