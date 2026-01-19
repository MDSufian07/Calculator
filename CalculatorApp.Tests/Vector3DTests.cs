using NUnit.Framework;
using CalculatorApp.Console.Vectors;

namespace CalculatorApp.Tests;

[TestFixture]
public class Vector3DTests
{
    [Test]
    public void Add_ReturnsCorrectVector()
    {
        var v1 = new Vector3D(1, 2, 3);
        var v2 = new Vector3D(4, 5, 6);

        var result = v1 + v2;

        Assert.That(result.X, Is.EqualTo(5));
        Assert.That(result.Y, Is.EqualTo(7));
        Assert.That(result.Z, Is.EqualTo(9));
    }

    [Test]
    public void Magnitude_ReturnsCorrectValue()
    {
        var vector = new Vector3D(2, 3, 6);

        var magnitude = vector.Magnitude();

        Assert.That(magnitude, Is.EqualTo(7).Within(0.0001));
    }

    [Test]
    public void DotProduct_ReturnsCorrectValue()
    {
        var v1 = new Vector3D(1, 2, 3);
        var v2 = new Vector3D(4, 5, 6);

        var dot = v1.Dot(v2);

        Assert.That(dot, Is.EqualTo(32));
    }
}