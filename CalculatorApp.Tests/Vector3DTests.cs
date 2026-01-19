using System;
using NUnit.Framework;
using CalculatorApp.Console.Vectors;

namespace CalculatorApp.Tests;

/// <summary>
/// Unit tests for the Vector3D class.
/// Tests vector operations including addition, subtraction, magnitude, dot product, and cross product.
/// </summary>
[TestFixture]
public class Vector3DTests
{
    #region Addition Tests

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

    #endregion

    #region Subtraction Tests

    [Test]
    public void Subtract_ReturnsCorrectVector()
    {
        var v1 = new Vector3D(5, 5, 5);
        var v2 = new Vector3D(2, 3, 1);

        var result = v1 - v2;

        Assert.That(result.X, Is.EqualTo(3));
        Assert.That(result.Y, Is.EqualTo(2));
        Assert.That(result.Z, Is.EqualTo(4));
    }

    #endregion

    #region Magnitude Tests

    [Test]
    public void Magnitude_ReturnsCorrectValue()
    {
        var vector = new Vector3D(2, 3, 6);

        var magnitude = vector.Magnitude();

        Assert.That(magnitude, Is.EqualTo(7).Within(0.0001));
    }

    [Test]
    public void Magnitude_ZeroVector_ReturnsZero()
    {
        var vector = new Vector3D(0, 0, 0);

        var magnitude = vector.Magnitude();

        Assert.That(magnitude, Is.EqualTo(0));
    }

    #endregion

    #region Dot Product Tests

    [Test]
    public void DotProduct_ReturnsCorrectValue()
    {
        var v1 = new Vector3D(1, 2, 3);
        var v2 = new Vector3D(4, 5, 6);

        var dot = v1.Dot(v2);

        Assert.That(dot, Is.EqualTo(32));
    }

    [Test]
    public void DotProduct_OrthogonalVectors_ReturnsZero()
    {
        var v1 = new Vector3D(1, 0, 0);
        var v2 = new Vector3D(0, 1, 0);

        var dot = v1.Dot(v2);

        Assert.That(dot, Is.EqualTo(0));
    }

    #endregion

    #region Cross Product Tests

    [Test]
    public void CrossProduct_ReturnsCorrectVector()
    {
        var v1 = new Vector3D(1, 0, 0);
        var v2 = new Vector3D(0, 1, 0);

        var cross = v1.Cross(v2);

        Assert.That(cross.X, Is.EqualTo(0));
        Assert.That(cross.Y, Is.EqualTo(0));
        Assert.That(cross.Z, Is.EqualTo(1));
    }

    [Test]
    public void CrossProduct_ParallelVectors_ReturnsZeroVector()
    {
        var v1 = new Vector3D(1, 2, 3);
        var v2 = new Vector3D(2, 4, 6);

        var cross = v1.Cross(v2);

        Assert.That(cross.X, Is.EqualTo(0).Within(0.0001));
        Assert.That(cross.Y, Is.EqualTo(0).Within(0.0001));
        Assert.That(cross.Z, Is.EqualTo(0).Within(0.0001));
    }

    [Test]
    public void CrossProduct_ResultIsOrthogonal()
    {
        var v1 = new Vector3D(1, 2, 3);
        var v2 = new Vector3D(4, 5, 6);

        var cross = v1.Cross(v2);

        // Cross product should be orthogonal to both vectors (dot product = 0)
        Assert.That(cross.Dot((IVector3)v1), Is.EqualTo(0).Within(0.0001));
        Assert.That(cross.Dot((IVector3)v2), Is.EqualTo(0).Within(0.0001));
    }

    #endregion

    #region Normalization Tests

    [Test]
    public void Normalize_ReturnsUnitVector()
    {
        var vector = new Vector3D(2, 3, 6);

        var normalized = vector.Normalize() as Vector3D;

        Assert.That(normalized?.Magnitude(), Is.EqualTo(1).Within(0.0001));
    }

    [Test]
    public void Normalize_ZeroVector_ThrowsException()
    {
        var vector = new Vector3D(0, 0, 0);

        Assert.Throws<InvalidOperationException>(() => vector.Normalize());
    }

    #endregion

    #region Distance Tests

    [Test]
    public void Distance_ReturnsCorrectValue()
    {
        var v1 = new Vector3D(0, 0, 0);
        var v2 = new Vector3D(1, 2, 2);

        var distance = v1.Distance(v2);

        Assert.That(distance, Is.EqualTo(3).Within(0.0001));
    }

    #endregion

    #region Scalar Multiplication Tests

    [Test]
    public void ScalarMultiplication_ReturnsCorrectVector()
    {
        var vector = new Vector3D(1, 2, 3);

        var result = vector * 2;

        Assert.That(result.X, Is.EqualTo(2));
        Assert.That(result.Y, Is.EqualTo(4));
        Assert.That(result.Z, Is.EqualTo(6));
    }

    [Test]
    public void ScalarMultiplication_Reversed_ReturnsCorrectVector()
    {
        var vector = new Vector3D(1, 2, 3);

        var result = 2 * vector;

        Assert.That(result.X, Is.EqualTo(2));
        Assert.That(result.Y, Is.EqualTo(4));
        Assert.That(result.Z, Is.EqualTo(6));
    }

    #endregion

    #region Equality Tests

    [Test]
    public void Equals_SameValues_ReturnsTrue()
    {
        var v1 = new Vector3D(1, 2, 3);
        var v2 = new Vector3D(1, 2, 3);

        Assert.That(v1.Equals(v2), Is.True);
    }

    [Test]
    public void Equals_DifferentValues_ReturnsFalse()
    {
        var v1 = new Vector3D(1, 2, 3);
        var v2 = new Vector3D(4, 5, 6);

        Assert.That(v1.Equals(v2), Is.False);
    }

    #endregion
}