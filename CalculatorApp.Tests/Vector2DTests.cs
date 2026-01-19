using System;
using NUnit.Framework;
using CalculatorApp.Console.Vectors;

namespace CalculatorApp.Tests;

/// <summary>
/// Unit tests for the Vector2D class.
/// Tests vector operations including addition, subtraction, magnitude, and dot product.
/// </summary>
[TestFixture]
public class Vector2DTests
{
    #region Addition Tests

    [Test]
    public void Add_ReturnsCorrectVector()
    {
        var v1 = new Vector2D(1, 2);
        var v2 = new Vector2D(3, 4);

        var result = v1 + v2;

        Assert.That(result.X, Is.EqualTo(4));
        Assert.That(result.Y, Is.EqualTo(6));
    }

    #endregion

    #region Subtraction Tests

    [Test]
    public void Subtract_ReturnsCorrectVector()
    {
        var v1 = new Vector2D(5, 5);
        var v2 = new Vector2D(2, 3);

        var result = v1 - v2;

        Assert.That(result.X, Is.EqualTo(3));
        Assert.That(result.Y, Is.EqualTo(2));
    }

    #endregion

    #region Magnitude Tests

    [Test]
    public void Magnitude_ReturnsCorrectValue()
    {
        var vector = new Vector2D(3, 4);

        var magnitude = vector.Magnitude();

        Assert.That(magnitude, Is.EqualTo(5).Within(0.0001));
    }

    [Test]
    public void Magnitude_ZeroVector_ReturnsZero()
    {
        var vector = new Vector2D(0, 0);

        var magnitude = vector.Magnitude();

        Assert.That(magnitude, Is.EqualTo(0));
    }

    #endregion

    #region Dot Product Tests

    [Test]
    public void DotProduct_ReturnsCorrectValue()
    {
        var v1 = new Vector2D(1, 2);
        var v2 = new Vector2D(3, 4);

        var dot = v1.Dot(v2);

        Assert.That(dot, Is.EqualTo(11));
    }

    [Test]
    public void DotProduct_OrthogonalVectors_ReturnsZero()
    {
        var v1 = new Vector2D(1, 0);
        var v2 = new Vector2D(0, 1);

        var dot = v1.Dot(v2);

        Assert.That(dot, Is.EqualTo(0));
    }

    #endregion

    #region Normalization Tests

    [Test]
    public void Normalize_ReturnsUnitVector()
    {
        var vector = new Vector2D(3, 4);

        var normalized = vector.Normalize() as Vector2D;

        Assert.That(normalized?.Magnitude(), Is.EqualTo(1).Within(0.0001));
    }

    [Test]
    public void Normalize_ZeroVector_ThrowsException()
    {
        var vector = new Vector2D(0, 0);

        Assert.Throws<InvalidOperationException>(() => vector.Normalize());
    }

    #endregion

    #region Distance Tests

    [Test]
    public void Distance_ReturnCorrectValue()
    {
        var v1 = new Vector2D(0, 0);
        var v2 = new Vector2D(3, 4);

        var distance = v1.Distance(v2);

        Assert.That(distance, Is.EqualTo(5).Within(0.0001));
    }

    #endregion

    #region Scalar Multiplication Tests

    [Test]
    public void ScalarMultiplication_ReturnsCorrectVector()
    {
        var vector = new Vector2D(2, 3);

        var result = vector * 2;

        Assert.That(result.X, Is.EqualTo(4));
        Assert.That(result.Y, Is.EqualTo(6));
    }

    [Test]
    public void ScalarMultiplication_Reversed_ReturnsCorrectVector()
    {
        var vector = new Vector2D(2, 3);

        var result = 2 * vector;

        Assert.That(result.X, Is.EqualTo(4));
        Assert.That(result.Y, Is.EqualTo(6));
    }

    #endregion

    #region Equality Tests

    [Test]
    public void Equals_SameValues_ReturnsTrue()
    {
        var v1 = new Vector2D(1, 2);
        var v2 = new Vector2D(1, 2);

        Assert.That(v1.Equals(v2), Is.True);
    }

    [Test]
    public void Equals_DifferentValues_ReturnsFalse()
    {
        var v1 = new Vector2D(1, 2);
        var v2 = new Vector2D(3, 4);

        Assert.That(v1.Equals(v2), Is.False);
    }

    #endregion
}