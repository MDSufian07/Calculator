namespace CalculatorApp.Console.Abstractions;

/// <summary>
/// Abstraction for console output operations following Interface Segregation Principle.
/// </summary>
public interface IConsoleOutput
{
    /// <summary>
    /// Writes a line of text to the console.
    /// </summary>
    void WriteLine(string message);

    /// <summary>
    /// Writes text without a newline to the console.
    /// </summary>
    void Write(string message);

    /// <summary>
    /// Writes an empty line to the console.
    /// </summary>
    void WriteLine();

    /// <summary>
    /// Clears the console output.
    /// </summary>
    void Clear();
}
