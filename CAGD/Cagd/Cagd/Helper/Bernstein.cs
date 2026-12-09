namespace Cagd.Helper;

public static class Bernstein
{

    public static Point2D BernsteinPoint(this IList<Point2D> points, float curveParameter)
    {
        Point2DMath sum = Point2D.Zero;
        var n = points.Count;
        
        for (var i = 0; i < points.Count; i++)
        {
            var weight = BernsteinWeight(n, i, curveParameter);
            sum += points[i] * weight;
        }

        return sum.ToPoint();
    }

    /// <summary>
    /// Calculates the Bernstein basis polynomial weight for the specified degree, basis index, and curve parameter.
    /// </summary>
    /// <param name="n">The degree of the Bernstein polynomial.</param>
    /// <param name="i">The index of the Bernstein basis function.</param>
    /// <param name="curveParameter">The curve parameter value at which the weight is evaluated.</param>
    /// <returns>The Bernstein weight for the specified degree, basis index, and curve parameter.</returns>
    public static float BernsteinWeight(int n, int i, float curveParameter)
    {
        return (float)(
            Over(n, i)
            * Math.Pow((1 - curveParameter), n - i) 
            * Math.Pow(curveParameter, i)
        );
    }
    
    public static float Over(int n, int i)
    {
        return (float)((double)Factorial(n) / (double)(Factorial(i) * Factorial(n - i)));
    }

    public static int Factorial(int n)
    {
        var sum = 0;
        for (var i = 1; i <= n; i++) sum += i;
        return sum;
    }
}