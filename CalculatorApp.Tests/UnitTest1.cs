using System;
using NUnit.Framework;
using CalculatorApp.Console;
using CalculatorApp.Console.Models;

namespace CalculatorApp.Tests;

/// <summary>
/// Unit tests for the Calculator class.
/// Tests all basic arithmetic operations with object parameters and result objects.
/// </summary>
[TestFixture]
public class CalculatorTests
{
    private ICalculator _calculator = null!;

    [SetUp]
    public void Setup()
    {
        _calculator = new Calculator();
    }

    #region Addition Tests

    [TestCase(10, 5, 15)]
    [TestCase(-10, 5, -5)]
    [TestCase(0, 0, 0)]
    [TestCase(2.5, 2.5, 5)]
    public void Add_ReturnsCorrectResult(double a, double b, double expected)
    {
        var parameters = new OperationParameters(a, b);
        var result = _calculator.Add(parameters);
        
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.EqualTo(expected));
    }

    [Test]
    public void Add_WithNullParameters_ReturnsFailure()
    {
        var result = _calculator.Add(null!);
        
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("null"));
    }

    #endregion

    #region Subtraction Tests

    [TestCase(10, 5, 5)]
    [TestCase(5, 10, -5)]
    [TestCase(0, 5, -5)]
    [TestCase(2.5, 1.5, 1)]
    public void Subtract_ReturnsCorrectResult(double a, double b, double expected)
    {
        var parameters = new OperationParameters(a, b);
        var result = _calculator.Subtract(parameters);
        
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.EqualTo(expected));
    }

    #endregion

    #region Multiplication Tests

    [TestCase(10, 5, 50)]
    [TestCase(-2, 5, -10)]
    [TestCase(0, 100, 0)]
    [TestCase(2.5, 2, 5)]
    public void Multiply_ReturnsCorrectResult(double a, double b, double expected)
    {
        var parameters = new OperationParameters(a, b);
        var result = _calculator.Multiply(parameters);
        
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.EqualTo(expected));
    }

    #endregion

    #region Division Tests

    [TestCase(10, 5, 2)]
    [TestCase(9, 3, 3)]
    [TestCase(-10, 5, -2)]
    [TestCase(5, 2, 2.5)]
    public void Divide_ReturnsCorrectResult(double a, double b, double expected)
    {
        var parameters = new OperationParameters(a, b);
        var result = _calculator.Divide(parameters);
        
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.EqualTo(expected));
    }

    [Test]
    public void Divide_ByZero_ReturnsFailure()
    {
        var parameters = new OperationParameters(10, 0);
        var result = _calculator.Divide(parameters);
        
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("Division by zero"));
    }

    [Test]
    public void Divide_ZeroByNumber_ReturnsZero()
    {
        var parameters = new OperationParameters(0, 5);
        var result = _calculator.Divide(parameters);
        
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.EqualTo(0));
    }

    #endregion

    #region Result Object Tests

    [Test]
    public void OperationResult_Success_HasCorrectProperties()
    {
        var result = OperationResult.Success(42);
        
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.EqualTo(42));
        Assert.That(result.ErrorMessage, Is.Null);
    }

    [Test]
    public void OperationResult_Failure_HasCorrectProperties()
    {
        var result = OperationResult.Failure("Test error");
        
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Value, Is.Null);
        Assert.That(result.ErrorMessage, Is.EqualTo("Test error"));
    }

    [Test]
    public void OperationResult_ToDisplayString_FormatsProperly()
    {
        var successResult = OperationResult.Success(42);
        var failureResult = OperationResult.Failure("Test error");
        
        Assert.That(successResult.ToDisplayString(), Does.Contain("Result"));
        Assert.That(failureResult.ToDisplayString(), Does.Contain("Error"));
    }

    #endregion

    #region OperationParameters Tests

    [Test]
    public void OperationParameters_StoresValuesCorrectly()
    {
        var parameters = new OperationParameters(5, 3);
        
        Assert.That(parameters.FirstValue, Is.EqualTo(5));
        Assert.That(parameters.SecondValue, Is.EqualTo(3));
    }

    [Test]
    public void OperationParameters_ToString_FormatsCorrectly()
    {
        var parameters = new OperationParameters(5, 3);
        
        Assert.That(parameters.ToString(), Does.Contain("5"));
        Assert.That(parameters.ToString(), Does.Contain("3"));
    }

    #endregion
}
