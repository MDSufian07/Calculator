namespace CalculatorApp.Console.Abstractions;

/// <summary>
/// Abstraction for console input operations following Interface Segregation Principle.
/// </summary>
public interface IConsoleInput
{
    /// <summary>
    /// Reads a number from the user with retry logic.
    /// </summary>
    double ReadNumber(string prompt);

    /// <summary>
    /// Reads a single character from the user.
    /// </summary>
    char ReadCharacter(string prompt);

    /// <summary>
    /// Reads a line of text from the user.
    /// </summary>
    string? ReadLine(string prompt);
}
