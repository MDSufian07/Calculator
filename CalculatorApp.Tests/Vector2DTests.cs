using NUnit.Framework;
using CalculatorApp.Console.Vectors;

namespace CalculatorApp.Tests;

[TestFixture]
public class Vector2DTests
{
    [Test]
    public void Add_ReturnsCorrectVector()
    {
        var v1 = new Vector2D(1, 2);
        var v2 = new Vector2D(3, 4);

        var result = v1 + v2;

        Assert.That(result.X, Is.EqualTo(4));
        Assert.That(result.Y, Is.EqualTo(6));
    }

    [Test]
    public void Subtract_ReturnsCorrectVector()
    {
        var v1 = new Vector2D(5, 5);
        var v2 = new Vector2D(2, 3);

        var result = v1 - v2;

        Assert.That(result.X, Is.EqualTo(3));
        Assert.That(result.Y, Is.EqualTo(2));
    }

    [Test]
    public void Magnitude_ReturnsCorrectValue()
    {
        var vector = new Vector2D(3, 4);

        var magnitude = vector.Magnitude();

        Assert.That(magnitude, Is.EqualTo(5).Within(0.0001));
    }

    [Test]
    public void DotProduct_ReturnsCorrectValue()
    {
        var v1 = new Vector2D(1, 2);
        var v2 = new Vector2D(3, 4);

        var dot = v1.Dot(v2);

        Assert.That(dot, Is.EqualTo(11));
    }
}