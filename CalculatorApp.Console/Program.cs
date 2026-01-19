using CalculatorApp.Console;
using CalculatorApp.Console.Vectors;

System.Console.WriteLine("==== MATH PROGRAM ====");
System.Console.WriteLine("1 - Normal Calculator");
System.Console.WriteLine("2 - Vector 2D");
System.Console.WriteLine("3 - Vector 3D");
System.Console.Write("Choose option: ");

char mainChoice = System.Console.ReadKey().KeyChar;
System.Console.WriteLine();

try
{
    switch (mainChoice)
    {
        case '1':
            RunCalculator();
            break;

        case '2':
            RunVector2D();
            break;

        case '3':
            RunVector3D();
            break;

        default:
            System.Console.WriteLine("Invalid choice.");
            break;
    }
}
catch (Exception ex)
{
    System.Console.WriteLine($"Error: {ex.Message}");
}

System.Console.WriteLine("\nPress any key to exit...");
System.Console.ReadKey();


// ====================
// NORMAL CALCULATOR
// ====================
static void RunCalculator()
{
    ICalculator calculator = new Calculator();

    double a = ReadNumber("Enter first number: ");
    double b = ReadNumber("Enter second number: ");

    System.Console.Write("Choose operation (+, -, *, /): ");
    char op = System.Console.ReadKey().KeyChar;
    System.Console.WriteLine();

    double result = op switch
    {
        '+' => calculator.Add(a, b),
        '-' => calculator.Subtract(a, b),
        '*' => calculator.Multiply(a, b),
        '/' => calculator.Divide(a, b),
        _ => throw new InvalidOperationException("Invalid operator")
    };

    System.Console.WriteLine($"Result: {result}");
}


// ====================
// VECTOR 2D
// ====================
static void RunVector2D()
{
    System.Console.WriteLine("\n--- Vector 2D ---");

    double x1 = ReadNumber("Vector A (x): ");
    double y1 = ReadNumber("Vector A (y): ");

    double x2 = ReadNumber("Vector B (x): ");
    double y2 = ReadNumber("Vector B (y): ");

    var v1 = new Vector2D(x1, y1);
    var v2 = new Vector2D(x2, y2);

    System.Console.Write("Operation (+, -, d=dot, m=magnitude): ");
    char op = System.Console.ReadKey().KeyChar;
    System.Console.WriteLine();

    switch (op)
    {
        case '+':
            var sum = v1 + v2;
            System.Console.WriteLine($"Result: ({sum.X}, {sum.Y})");
            break;

        case '-':
            var diff = v1 - v2;
            System.Console.WriteLine($"Result: ({diff.X}, {diff.Y})");
            break;

        case 'd':
            System.Console.WriteLine($"Dot Product: {v1.Dot(v2)}");
            break;

        case 'm':
            System.Console.WriteLine($"Magnitude of A: {v1.Magnitude()}");
            break;

        default:
            System.Console.WriteLine("Invalid operation");
            break;
    }
}


// ====================
// VECTOR 3D
// ====================
static void RunVector3D()
{
    System.Console.WriteLine("\n--- Vector 3D ---");

    double x1 = ReadNumber("Vector A (x): ");
    double y1 = ReadNumber("Vector A (y): ");
    double z1 = ReadNumber("Vector A (z): ");

    double x2 = ReadNumber("Vector B (x): ");
    double y2 = ReadNumber("Vector B (y): ");
    double z2 = ReadNumber("Vector B (z): ");

    var v1 = new Vector3D(x1, y1, z1);
    var v2 = new Vector3D(x2, y2, z2);

    System.Console.Write("Operation (+, -, d=dot, m=magnitude): ");
    char op = System.Console.ReadKey().KeyChar;
    System.Console.WriteLine();

    switch (op)
    {
        case '+':
            var sum = v1 + v2;
            System.Console.WriteLine($"Result: ({sum.X}, {sum.Y}, {sum.Z})");
            break;

        case '-':
            var diff = v1 - v2;
            System.Console.WriteLine($"Result: ({diff.X}, {diff.Y}, {diff.Z})");
            break;

        case 'd':
            System.Console.WriteLine($"Dot Product: {v1.Dot(v2)}");
            break;

        case 'm':
            System.Console.WriteLine($"Magnitude of A: {v1.Magnitude()}");
            break;

        default:
            System.Console.WriteLine("Invalid operation");
            break;
    }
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
