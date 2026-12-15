using Cagd.Helper;
using Shouldly;

namespace Cagd.Tests;

[TestClass]
public class BernsteinTests
{
    [TestMethod]
    public void Factorial_CalculatesCorrectValues()
    {
        Bernstein.Factorial(0).ShouldBe(1);
        Bernstein.Factorial(1).ShouldBe(1);
        Bernstein.Factorial(2).ShouldBe(2);
        Bernstein.Factorial(3).ShouldBe(6);
        Bernstein.Factorial(4).ShouldBe(24);
        Bernstein.Factorial(5).ShouldBe(120);
    }

    [TestMethod]
    public void Factorial_ThrowsOnNegative()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => Bernstein.Factorial(-1));
    }

    [TestMethod]
    public void Over_CalculatesBinomialCoefficients()
    {
        // For n = 3: row of Pascal's triangle is 1, 3, 3, 1
        Bernstein.Over(3, 0).ShouldBe(1f);
        Bernstein.Over(3, 1).ShouldBe(3f);
        Bernstein.Over(3, 2).ShouldBe(3f);
        Bernstein.Over(3, 3).ShouldBe(1f);

        // For n = 4: 1, 4, 6, 4, 1
        Bernstein.Over(4, 0).ShouldBe(1f);
        Bernstein.Over(4, 1).ShouldBe(4f);
        Bernstein.Over(4, 2).ShouldBe(6f);
        Bernstein.Over(4, 3).ShouldBe(4f);
        Bernstein.Over(4, 4).ShouldBe(1f);
    }

    [TestMethod]
    public void Over_BoundaryAndInvalidIndices()
    {
        Bernstein.Over(0, 0).ShouldBe(1f);
        Bernstein.Over(3, -1).ShouldBe(0f);
        Bernstein.Over(3, 4).ShouldBe(0f);
    }

    [TestMethod]
    public void BernsteinWeight_SumToOne()
    {
        int n = 3;
        for (float t = 0f; t <= 1.0f; t += 0.1f)
        {
            float sum = 0f;
            for (int i = 0; i <= n; i++)
            {
                sum += Bernstein.BernsteinWeight(n, i, t);
            }
            sum.ShouldBe(1.0f, 0.0001);
        }
    }

    [TestMethod]
    public void BernsteinPoint_MatchesDeCasteljau()
    {
        var points = new List<Point2D>
        {
            new(0, 0),
            new(2, 6),
            new(5, 8),
            new(10, 2)
        };

        for (float t = 0f; t <= 1.0f; t += 0.05f)
        {
            var deCasteljauPoint = points.DeCasteljauPoint(t);
            var bernsteinPoint = points.BernsteinPoint(t);

            bernsteinPoint.X.ShouldBe(deCasteljauPoint.X, 0.001);
            bernsteinPoint.Y.ShouldBe(deCasteljauPoint.Y, 0.001);
        }
    }

    [TestMethod]
    public void BernsteinPoint_Endpoints()
    {
        var points = new List<Point2D>
        {
            new(1, 2),
            new(3, 8),
            new(7, 4)
        };

        var start = points.BernsteinPoint(0f);
        start.X.ShouldBe(1f, 0.0001);
        start.Y.ShouldBe(2f, 0.0001);

        var end = points.BernsteinPoint(1f);
        end.X.ShouldBe(7f, 0.0001);
        end.Y.ShouldBe(4f, 0.0001);
    }
}
