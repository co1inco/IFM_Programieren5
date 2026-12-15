using System.Windows.Media;
using Cagd.Helper;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Linq;
using Cagd.Messages;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

namespace Cagd;

public partial class DeCasteljauViewModel : ObservableObject, IBezierViewModel
{
    private readonly object _owner;
    private PolygonTrain? _polygonTrain;
    
    /// <summary>
    /// List of all deCasteljau points for the current curve parameter
    /// </summary>
    private readonly List<DrawablePoint> _points = new();
    private readonly DrawableCollection _pointCollection = new();
    private readonly List<DrawableLine> _lines = new();
    private readonly DrawableCollection _lineCollection = new();
    private readonly List<DrawableLine> _helperLines = new();
    private readonly DrawableCollection _helperLineCollection = new();
    
    public DeCasteljauViewModel(object owner)
    {
        _owner = owner;
        // DrawableCollection.Drawables.Add(_pointCollection);
        // DrawableCollection.Drawables.Add(_lineCollection);
        
        DrawableCollection.Drawables.Add(_lineCollection);
        DrawableCollection.Drawables.Add(_helperLineCollection);
        DrawableCollection.Drawables.Add(_pointCollection);
        DrawableCollection.IsVisible = false;
        _helperLineCollection.IsVisible = false;
    }
    
    public bool ShowSegment
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                DrawableCollection.IsVisible = value;
                if (value)
                {
                    // if (!DrawableCollection.Drawables.Contains(_lineCollection))
                    //     DrawableCollection.Drawables.Add(_lineCollection);
                    // if (!DrawableCollection.Drawables.Contains(_helperLineCollection))
                    //     DrawableCollection.Drawables.Add(_helperLineCollection);
                    // if (!DrawableCollection.Drawables.Contains(_pointCollection))
                    //     DrawableCollection.Drawables.Add(_pointCollection);
                }
                else
                {
                    // DrawableCollection.Drawables.Remove(_helperLineCollection);
                    // DrawableCollection.Drawables.Remove(_pointCollection);
                    // DrawableCollection.Drawables.Remove(_lineCollection);
                }
            }
        }
    }

    public float CurveParameter
    {
        get;
        set
        {
            // if (value < 0) value = 0;
            // if (value > 1) value = 1;
            if (SetProperty(ref field, value))
            {
                UpdatePoints();
                SplitCurveCommand.NotifyCanExecuteChanged();
            }
        }
    } = 0.5f;

    public Brush Color
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
                RebuildDrawables();
        }
    } = Brushes.Green;

    public Brush ExtensionColor
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
                RebuildDrawables();
        }
    } = Brushes.Wheat;
    

    public DrawableCollection DrawableCollection { get; } = new();

    public bool CanSplit => true; /*CurveParameter is > 0 and < 1;*/
    
    [RelayCommand(CanExecute = nameof(CanSplit))]
    private void SplitCurve()
    {
        if (_polygonTrain is null)
            return;
        
        var a = (IReadOnlyList<Point2D>)_polygonTrain.BezierSlice(0, CurveParameter);
        var b = (IReadOnlyList<Point2D>)_polygonTrain.BezierSlice(CurveParameter, 1);
        
        App.Current.Messenger.Send(new SplitCurveMessage(a, b, _owner));
    }
    
    

    public void FromPolygonTrain(PolygonTrain polygonTrain)
    {
        _polygonTrain = polygonTrain;
        RebuildDrawables();
    }


    private void RebuildDrawables()
    {
        _points.Clear();
        _pointCollection.Drawables.Clear();
        _lines.Clear();
        _lineCollection.Drawables.Clear();
        _helperLines.Clear();
        _helperLineCollection.Drawables.Clear();
        
        if (_polygonTrain is null || _polygonTrain.Count < 2)
            return;
        
        CreateBezierPoints(_polygonTrain.Vertices);
        if (_points.LastOrDefault() is { } p)
        {
            p.Color = Brushes.Yellow;
            p.Radius = 0.6f;
        }


        float min = -1.0f;
        float max = 2.0f;
        int sampleResolution = 100;
        // _curve.Drawables.Clear();

        var step = (max - min) / sampleResolution;
        var previousPoint = _polygonTrain.DeCasteljauPoint(min);
        for (float t = min + step; t <= max; t += step)
        {
            var point = _polygonTrain.DeCasteljauPoint(t);
            var drawable = new DrawableLine(previousPoint, point) { Color = Brushes.Blue };
            // _curve.Drawables.Add(drawable);
            previousPoint = point;
        }
    }

    /// <summary>
    /// Visualizes the DeCasteljau algorithm
    /// </summary>
    /// <param name="points"></param>
    private void CreateBezierPoints(IList<Point2D> points)
    {

        List<Point2D> newPoints = [];
        foreach (var (p1, p2) in points.Offset())
        {
            // Add line between points
            // adding them here would draw over the polygons base lines
            // var line = new DrawableLine(p1, p2) { Color = Color, Thickness = 0.1f };
            // _lines.Add(line);
            // _pointCollection.Drawables.Add(line);
            
            // calculate point between points
            var point = (p1.ToVector() * CurveParameter + p2.ToVector() * (1-CurveParameter)).ToPoint();
            newPoints.Add(point);
            
            var drawable = DrawablePoint.FromCenter(point, 0.3f, Color);
            _points.Add(drawable);
            _pointCollection.Drawables.Add(drawable);
        }

        foreach (var (p1, p2) in newPoints.Offset())
        {
            var line = new DrawableLine(p1, p2) { Color = Color, Thickness = 0.07f };
            _lines.Add(line);
            _pointCollection.Drawables.Add(line);
        }
        
        AddExtensionLine(points[0], points[1], newPoints[0]);
        AddExtensionLine(points[^1], points[^2], newPoints[^1]);
        
        if (newPoints.Count > 1)
            CreateBezierPoints(newPoints);
        
    }

    private void AddExtensionLine(Point2D s1, Point2D s2, Point2D p)
    {
        var s = ((p - s1).LengthSquared < (p - s2).LengthSquared) ? s1 : s2;
        var line = new DrawableLine(p, s) { Color = ExtensionColor, Thickness = 0.05f };
        _helperLines.Add(line);
        _helperLineCollection.Drawables.Add(line);
    }
    

    private void UpdatePoints()
    {
        if (_polygonTrain is null || _polygonTrain.Count < 2)
            return;
        
        UpdatePoints(
            [.. _polygonTrain.Vertices],
            [.. _points],
            [.. _lines],
            [.. _helperLines]
        );

        _helperLineCollection.IsVisible = CurveParameter is < 0 or > 1;
    }   

    /// <summary>
    /// Update DeCasteljau points and lines
    /// </summary>
    /// <param name="prevPoints">The points of the previous iteration / the source polygon points</param>
    /// <param name="points">The remaining DeCasteljau points</param>
    /// <param name="lines">The remaining lines</param>
    /// <param name="extensionLines">The remaining extension lines</param>
    private void UpdatePoints(Point2D[] prevPoints, DrawablePoint[] points, Span<DrawableLine> lines, Span<DrawableLine> extensionLines)
    {
        // between each point there is a control point -> reducing the number of points by 1
        var controlPointCount = prevPoints.Length - 1;
        
        for (int i = 0; i < controlPointCount; i++)
        {
            if (_points.ElementAtOrDefault(i) is not { } d)
                continue;

            var a = prevPoints[i];
            var b = prevPoints[i + 1];
            
            // deCasteljau: Calculate in-between point based on the curve parameter (weight)  
            // var point = (a * CurveParameter + b * (1 - CurveParameter)).ToPoint();
            var point = (a * (1 - CurveParameter) + b * (CurveParameter)).ToPoint();
            points[i].Position = point;
        }

        for (int i = 0; i < controlPointCount - 1; i++)
        {
            lines[i].P1 = points[i].Position;
            lines[i].P2 = points[i + 1].Position;
        }

        UpdateExtensionLine(extensionLines[0], prevPoints[0], prevPoints[1], points[0].Position);
        UpdateExtensionLine(extensionLines[1], prevPoints[^1], prevPoints[^2], points[controlPointCount -1].Position);
        
        if (controlPointCount > 1)
        {
            UpdatePoints(
                points
                    .Take(controlPointCount)
                    .Select(x => x.Position)
                    .ToArray(),
                points.Skip(controlPointCount).ToArray(), 
                lines[(controlPointCount - 1)..],
                extensionLines[2..]
            );
        }
    }
    
    private void UpdateExtensionLine(DrawableLine line, Point2D s1, Point2D s2, Point2D p)
    {
        var s = ((p - s1).LengthSquared < (p - s2).LengthSquared) ? s1 : s2;
        line.P1 = s;
        line.P2 = p;
    }
    
}