using System.Windows.Media;
using Cagd.Helper;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Cagd.ViewModels;

public enum BezierCalculationOption
{
    None,
    DeCasteljau,
    DeCasteljauExtended,
    Bernstein
}


public class BezierCurveViewModel : ObservableObject
{
    private static Random Random = new Random(42);
    
    
    private readonly DrawableCollection _curve = new();
    private PolygonTrain? _polygonTrain;

    public IDrawableObject Drawable => _curve;


    public BezierCalculationOption Option
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
                RebuildLines();
        }
    } = BezierCalculationOption.DeCasteljau;

    public BezierCalculationOption[] Options { get; } = Enum.GetValues<BezierCalculationOption>();

    public Brush Brush { get; set; } = SelectBrush();
    
    
    public void UpdatePolygon(PolygonTrain train)
    {
        _polygonTrain = train;
        RebuildLines();
    }
    

    private void RebuildLines()
    {
        _curve.Drawables.Clear();
        
        if (_polygonTrain is null)
            return;

        float min = 0f;
        float max = 1f;
        int sampleResolution = 100;
        
        switch (Option)
        {
            case BezierCalculationOption.DeCasteljauExtended:
                BuildDeCasteljau(-1, 2, sampleResolution);
                break;
            case BezierCalculationOption.DeCasteljau:
                BuildDeCasteljau(min, max, sampleResolution);
                break;
            case BezierCalculationOption.Bernstein:
                BuildBernstein(min, max, sampleResolution);
                break;
            default:
                break;
        }
    }

    private void BuildDeCasteljau(float min, float max, int resolution)
    {
        if (_polygonTrain is null)
            return;

        var step = (max - min) / resolution;
        var previousPoint = _polygonTrain.DeCasteljauPoint(min);
        for (float t = min + step; t <= max; t += step)
        {
            var point = _polygonTrain.DeCasteljauPoint(t);
            var drawable = new DrawableLine(previousPoint, point)
            {
                // Color = Brushes.Blue
                // Color = SelectBrush()
                Color = Brush
            };
            _curve.Drawables.Add(drawable);
            previousPoint = point;
        }
    }

    public void BuildBernstein(float min, float max, int resolution)
    {
        if (_polygonTrain is null)
            return;

        var step = (max - min) / resolution;
        var previousPoint = _polygonTrain.Vertices.BernsteinPoint(min);
        for (float t = min + step; t <= max; t += step)
        {
            var point = _polygonTrain.Vertices.BernsteinPoint(t);
            var drawable = new DrawableLine(previousPoint, point)
            {
                // Color = Brushes.Blue
                // Color = SelectBrush()
                Color = Brush
            };
            _curve.Drawables.Add(drawable);
            previousPoint = point;
        }
    }
    
    private static Brush SelectBrush()
    {
        return new SolidColorBrush(Color.FromRgb(
            (byte)Random.Next(0, 255),
            (byte)Random.Next(0, 255),
            (byte)Random.Next(0, 255)
        ));
    }
}