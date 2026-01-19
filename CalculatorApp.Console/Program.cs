using CalculatorApp.Console;

ICalculator calculator = new Calculator();

double a = ReadNumber("Enter first number: ");
double b = ReadNumber("Enter second number: ");

System.Console.WriteLine();
System.Console.Write("Choose operation (+, -, *, /): ");
char operation = System.Console.ReadKey().KeyChar;

System.Console.WriteLine();

try
{
    double result = operation switch
    {
        '+' => calculator.Add(a, b),
        '-' => calculator.Subtract(a, b),
        '*' => calculator.Multiply(a, b),
        '/' => calculator.Divide(a, b),
        _   => throw new InvalidOperationException("Invalid operation symbol.")
    };

    System.Console.WriteLine($"Result: {result}");
}
catch (Exception ex)
{
    System.Console.WriteLine($"Error: {ex.Message}");
}

static double ReadNumber(string message)
{
    while (true)
    {
        System.Console.Write(message);
        if (double.TryParse(System.Console.ReadLine(), out double value))
            return value;

        System.Console.WriteLine("Invalid number, try again.");
    }
}