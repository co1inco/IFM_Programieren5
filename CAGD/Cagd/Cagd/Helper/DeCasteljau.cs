namespace Cagd.Helper;

public static class DeCasteljau
{


    public static Point2D DeCasteljauPoint(this PolygonTrain polygon, float curveParameter) =>
        DeCasteljauPoint(polygon.Vertices, curveParameter);

    public static Point2D DeCasteljauPoint(this IList<Point2D> points, float curveParameter)
    {
        if (points.Count == 0) return new Point2D(0, 0);

        while (points.Count > 1)
        {
            points = points
                .Offset()
                .Select(x => (x.Item1 * (1 - curveParameter) + x.Item2 * (curveParameter)).ToPoint())
                .ToArray();
        }
        
        return points[0];
    }


    public static Point2D BlossomPoint(this PolygonTrain polygon, IList<float> parameters) => 
        BlossomPoint(polygon.Vertices, parameters);
    
    public static Point2D BlossomPoint(this IList<Point2D> points, IList<float> parameters)
    {
        if (points.Count != parameters.Count + 1) 
            throw new ArgumentException(nameof(parameters));

        foreach (var parameter in parameters)
        {
            points = points
                .Offset()
                .Select(x => (x.Item1 * (1 - parameter) + x.Item2 * (parameter)).ToPoint())
                .ToArray();
        }

        return points[0];
    }
    
    public static Point2D BlossomPoint(this IList<Point2D> points, ReadOnlySpan<float> parameters)
    {
        if (points.Count != parameters.Length + 1) 
            throw new ArgumentException(nameof(parameters));

        foreach (var parameter in parameters)
        {
            points = points
                .Offset()
                .Select(x => (x.Item1 * (1 - parameter) + x.Item2 * (parameter)).ToPoint())
                .ToArray();
        }

        return points[0];
    }
    

    /// <summary>
    /// Get the number of parameters needed for blossoming
    /// </summary>
    /// <param name="polygon"></param>
    /// <returns></returns>
    public static int BlossomParameterCount(this PolygonTrain polygon) => BlossomParameterCount(polygon.Vertices);
    
    /// <summary>
    /// Get the number of parameters needed for blossoming
    /// </summary>
    /// <param name="points"></param>
    /// <returns></returns>
    public static int BlossomParameterCount(this IList<Point2D> points) => points.Count - 1;

    
    public static IList<Point2D> BezierSlice(this PolygonTrain polygon, float a, float b) => 
        BezierSlice(polygon.Vertices, a, b);
    
    public static IList<Point2D> BezierSlice(this IList<Point2D> points, float a, float b)
    {
        var slicePoints = points.ToArray();
        var blossomPoints = points.BlossomParameterCount();
        Span<float> parameters = stackalloc float[blossomPoints];
        
        for (int i = 0; i < points.Count; i++)
        {
            // fill parameters for each point.
            // first point will only have a
            // last point will only have b
            // each step replaces an a for a b
            // Note: initialize parameters with only a and replace one with b each loop. Do not replace on first loop
            for (int j = 0; j < blossomPoints; j++)
            {
                parameters[j] = i > j ? b : a;
            }
        
            slicePoints[i] =  BlossomPoint(points, parameters);
        }
        
        return slicePoints;
    }

    // public static IEnumerable<Point2D> CreateCurve(IEnumerable<Point2D> points, float tMin, float tMax, int resolution)
    // {
    //     var increment = (tMax - tMin) / resolution;
    //     
    //     for (var i = 0; i < resolution; i++)
    //     {
    //         
    //     }
    //     
    //     
    // }

    public static (Point2D A, Point2D B) DeCasteljauGradient(this PolygonTrain polygon, float t) =>
        DeCasteljauGradient(polygon.Vertices, t);
    
    public static (Point2D A, Point2D B) DeCasteljauGradient(this IList<Point2D> points, float t)
    {
        if (points.Count == 0) return (Point2D.Zero, Point2D.Zero);
        if (points.Count == 1) return (Point2D.Zero, points[0]);

        while (points.Count > 2)
        {
            points = points
                .Offset()
                .Select(x => (x.Item1 * (1 - t) + x.Item2 * (t)).ToPoint())
                .ToArray();
        }
        
        return (points[0], points[1]);
    }
    
}