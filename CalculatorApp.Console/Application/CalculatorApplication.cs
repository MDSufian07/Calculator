using CalculatorApp.Console.Factories;

namespace CalculatorApp.Console.Application;

/// <summary>
/// Main application orchestrator following the Facade Pattern.
/// Centralizes the main program flow and handles menu selection.
/// </summary>
public class CalculatorApplication
{
    private readonly ApplicationFactory _factory;

    public CalculatorApplication(ApplicationFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    /// <summary>
    /// Runs the main application menu loop.
    /// </summary>
    public void Run()
    {
        var output = _factory.GetConsoleOutput();
        var input = _factory.GetConsoleInput();

        output.WriteLine("==== MATH PROGRAM ====");
        output.WriteLine("1 - Normal Calculator");
        output.WriteLine("2 - Vector 2D");
        output.WriteLine("3 - Vector 3D");
        output.Write("Choose option: ");

        char mainChoice = input.ReadCharacter("");
        output.WriteLine("");

        try
        {
            switch (mainChoice)
            {
                case '1':
                    var calculatorHandler = _factory.CreateCalculatorHandler();
                    calculatorHandler.Execute();
                    break;

                case '2':
                    var vector2DHandler = _factory.CreateVector2DHandler();
                    vector2DHandler.Execute();
                    break;

                case '3':
                    var vector3DHandler = _factory.CreateVector3DHandler();
                    vector3DHandler.Execute();
                    break;

                default:
                    output.WriteLine("Invalid choice.");
                    break;
            }
        }
        catch (Exception ex)
        {
            output.WriteLine($"Error: {ex.Message}");
        }

        output.WriteLine("\nPress any key to exit...");
        input.ReadCharacter("");
    }
}
