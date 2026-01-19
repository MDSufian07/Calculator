using CalculatorApp.Console.Abstractions;
using CalculatorApp.Console.Vectors;

namespace CalculatorApp.Console.Operations;

/// <summary>
/// Handles Vector2D operations with dependency injection.
/// Follows Single Responsibility Principle.
/// </summary>
public class Vector2DOperationHandler : IVectorOperationHandler
{
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;

    public Vector2DOperationHandler(IConsoleInput input, IConsoleOutput output)
    {
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public void Execute()
    {
        _output.WriteLine("\n--- Vector 2D ---");

        double x1 = _input.ReadNumber("Vector A (x): ");
        double y1 = _input.ReadNumber("Vector A (y): ");

        double x2 = _input.ReadNumber("Vector B (x): ");
        double y2 = _input.ReadNumber("Vector B (y): ");

        var v1 = new Vector2D(x1, y1);
        var v2 = new Vector2D(x2, y2);

        _output.Write("Operation (+, -, d=dot, m=magnitude): ");
        char op = _input.ReadCharacter("");
        _output.WriteLine("");

        try
        {
            switch (op)
            {
                case '+':
                    var sum = v1 + v2;
                    _output.WriteLine($"Result: ({sum.X}, {sum.Y})");
                    break;

                case '-':
                    var diff = v1 - v2;
                    _output.WriteLine($"Result: ({diff.X}, {diff.Y})");
                    break;

                case 'd':
                    _output.WriteLine($"Dot Product: {v1.Dot(v2)}");
                    break;

                case 'm':
                    _output.WriteLine($"Magnitude of A: {v1.Magnitude()}");
                    break;

                default:
                    _output.WriteLine("Invalid operation");
                    break;
            }
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Error: {ex.Message}");
        }
    }
}
