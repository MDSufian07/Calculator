using CalculatorApp.Console.Abstractions;
using CalculatorApp.Console.Infrastructure;
using CalculatorApp.Console.Operations;

namespace CalculatorApp.Console.Factories;

/// <summary>
/// Application factory for dependency injection and composition.
/// Follows Factory Pattern and centralizes object creation.
/// </summary>
public class ApplicationFactory
{
    private readonly IConsoleInput _consoleInput;
    private readonly IConsoleOutput _consoleOutput;
    private readonly ICalculator _calculator;

    public ApplicationFactory()
    {
        _consoleInput = new ConsoleService();
        _consoleOutput = new ConsoleService();
        _calculator = new Calculator();
    }

    /// <summary>
    /// Creates a calculator operation handler.
    /// </summary>
    public ICalculatorOperationHandler CreateCalculatorHandler()
    {
        return new CalculatorOperationHandler(_calculator, _consoleInput, _consoleOutput);
    }

    /// <summary>
    /// Creates a Vector2D operation handler.
    /// </summary>
    public IVectorOperationHandler CreateVector2DHandler()
    {
        return new Vector2DOperationHandler(_consoleInput, _consoleOutput);
    }

    /// <summary>
    /// Creates a Vector3D operation handler.
    /// </summary>
    public IVectorOperationHandler CreateVector3DHandler()
    {
        return new Vector3DOperationHandler(_consoleInput, _consoleOutput);
    }

    /// <summary>
    /// Gets the console output service.
    /// </summary>
    public IConsoleOutput GetConsoleOutput()
    {
        return _consoleOutput;
    }

    /// <summary>
    /// Gets the console input service.
    /// </summary>
    public IConsoleInput GetConsoleInput()
    {
        return _consoleInput;
    }
}
