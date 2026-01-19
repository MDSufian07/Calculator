using System;
using NUnit.Framework;
using CalculatorApp.Console;

namespace CalculatorApp.Tests;

/// <summary>
/// Unit tests for the Calculator class.
/// Tests all basic arithmetic operations and error handling.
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
        Assert.That(_calculator.Add(a, b), Is.EqualTo(expected));
    }

    #endregion

    #region Subtraction Tests

    [TestCase(10, 5, 5)]
    [TestCase(5, 10, -5)]
    [TestCase(0, 5, -5)]
    [TestCase(2.5, 1.5, 1)]
    public void Subtract_ReturnsCorrectResult(double a, double b, double expected)
    {
        Assert.That(_calculator.Subtract(a, b), Is.EqualTo(expected));
    }

    #endregion

    #region Multiplication Tests

    [TestCase(10, 5, 50)]
    [TestCase(-2, 5, -10)]
    [TestCase(0, 100, 0)]
    [TestCase(2.5, 2, 5)]
    public void Multiply_ReturnsCorrectResult(double a, double b, double expected)
    {
        Assert.That(_calculator.Multiply(a, b), Is.EqualTo(expected));
    }

    #endregion

    #region Division Tests

    [TestCase(10, 5, 2)]
    [TestCase(9, 3, 3)]
    [TestCase(-10, 5, -2)]
    [TestCase(5, 2, 2.5)]
    public void Divide_ReturnsCorrectResult(double a, double b, double expected)
    {
        Assert.That(_calculator.Divide(a, b), Is.EqualTo(expected));
    }

    [Test]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() =>
            _calculator.Divide(10, 0)
        );
    }

    [Test]
    public void Divide_ZeroByNumber_ReturnsZero()
    {
        var result = _calculator.Divide(0, 5);
        Assert.That(result, Is.EqualTo(0));
    }

    #endregion
}
