using CalculatorApp.Console.Abstractions;
using CalculatorApp.Console.Models;

namespace CalculatorApp.Console.Operations;

public class CalculatorOperationHandler<T> : ICalculatorOperationHandler 
    where T : struct, IComparable, IFormattable, IConvertible
{
    private readonly ICalculator<T> _calculator;
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;
    private readonly Dictionary<char, Func<OperationParameters<T>, IOperationResult<T>>> _operations;

    public CalculatorOperationHandler(ICalculator<T> calculator, IConsoleInput input, IConsoleOutput output)
    {
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _output = output ?? throw new ArgumentNullException(nameof(output));

        _operations = new Dictionary<char, Func<OperationParameters<T>, IOperationResult<T>>>
        {
            { '+', _calculator.Add },
            { '-', _calculator.Subtract },
            { '*', _calculator.Multiply },
            { '/', _calculator.Divide }
        };
    }

    public void AddOperation(char symbol, Func<OperationParameters<T>, IOperationResult<T>> operation)
    {
        if (operation == null)
            throw new ArgumentNullException(nameof(operation));
        _operations[symbol] = operation;
    }

    public void Execute()
    {
        _output.WriteLine("\n--- Calculator ---");

        double aDouble = _input.ReadNumber("Enter first number: ");
        double bDouble = _input.ReadNumber("Enter second number: ");

        T a = (T)Convert.ChangeType(aDouble, typeof(T));
        T b = (T)Convert.ChangeType(bDouble, typeof(T));

        _output.Write("Choose operation (");
        _output.Write(string.Join(", ", _operations.Keys));
        _output.WriteLine("): ");
        
        char op = _input.ReadCharacter("");
        _output.WriteLine("");

        try
        {
            OperationParameters<T> parameters = new OperationParameters<T>(a, b);

            if (_operations.TryGetValue(op, out var operation))
            {
                IOperationResult<T> result = operation(parameters);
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

public class CalculatorOperationHandler : CalculatorOperationHandler<double>, ICalculatorOperationHandler
{
    public CalculatorOperationHandler(ICalculator<double> calculator, IConsoleInput input, IConsoleOutput output)
        : base(calculator, input, output) { }
}
