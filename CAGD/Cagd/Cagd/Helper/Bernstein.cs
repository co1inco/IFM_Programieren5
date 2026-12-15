namespace Cagd.Helper;

public static class Bernstein
{

    public static Point2D BernsteinPoint(this PolygonTrain polygonTrain, float curveParameter) =>
        BernsteinPoint(polygonTrain.Vertices, curveParameter);
    
    public static Point2D BernsteinPoint(this IList<Point2D> points, float curveParameter)
    {
        if (points.Count == 0) return Point2D.Zero;

        Point2DMath sum = Point2D.Zero;
        var n = points.Count - 1;
        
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
        if (i < 0 || i > n) return 0f;
        return (float)((double)Factorial(n) / ((double)Factorial(i) * Factorial(n - i)));
    }

    public static int Factorial(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "Factorial is not defined for negative numbers.");
        var result = 1;
        for (var i = 2; i <= n; i++) result *= i;
        return result;
    }

    public static Vector2D BernsteinGradient(this PolygonTrain polygonTrain, float t) =>
        BernsteinGradient(polygonTrain.Vertices, t);
    
    public static Vector2D BernsteinGradient(this IList<Point2D> points, float t)
    {
        if (points.Count == 0) return Vector2D.Zero;

        Vector2D sum = Vector2D.Zero;
        var n = points.Count - 1;
        
        for (var i = 0; i < points.Count - 1; i++)
        {
            // delta bi
            var delta = points[i + 1] - points[i];
            
            // Bi
            var weight = BernsteinWeight(n - 1, i, t);
            
            sum += delta * weight;
        }

        return sum;
    }
}