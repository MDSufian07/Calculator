using CalculatorApp.Console.Abstractions;

namespace CalculatorApp.Console.Infrastructure;

/// <summary>
/// Concrete implementation of console I/O operations.
/// Implements both IConsoleInput and IConsoleOutput (Interface Segregation).
/// </summary>
public class ConsoleService : IConsoleInput, IConsoleOutput
{
    public double ReadNumber(string prompt)
    {
        while (true)
        {
            Write(prompt);
            if (double.TryParse(System.Console.ReadLine(), out double value))
                return value;

            WriteLine("Invalid number, try again.");
        }
    }

    public char ReadCharacter(string prompt)
    {
        Write(prompt);
        return System.Console.ReadKey().KeyChar;
    }

    public string? ReadLine(string prompt)
    {
        Write(prompt);
        return System.Console.ReadLine();
    }

    public void WriteLine(string message) => System.Console.WriteLine(message);

    public void WriteLine() => System.Console.WriteLine();

    public void Write(string message) => System.Console.Write(message);

    public void Clear() => System.Console.Clear();
}
