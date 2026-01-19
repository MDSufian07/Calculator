using CalculatorApp.Console;
using CalculatorApp.Console.Application;
using CalculatorApp.Console.Factories;

// Create application factory for dependency injection
var factory = new ApplicationFactory();

// Create and run the main application
var app = new CalculatorApplication(factory);
app.Run();

