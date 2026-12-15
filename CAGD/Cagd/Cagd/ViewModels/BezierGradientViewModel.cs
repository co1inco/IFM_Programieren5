using System.Windows.Media;
using Cagd.Helper;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Cagd.ViewModels;

public enum BezierGradientMode
{
    DeGasteljau,
    DeGasteljauUnit,
    Bernstein
}

public class BezierGradientViewModel : ObservableObject
{
    private readonly DrawableCollection _drawables;
    private readonly DrawableLine _line;
    private PolygonTrain? _polygonTrain;

    public BezierGradientViewModel()
    {
        _line = new DrawableLine(Point2D.Zero, Point2D.Zero)
        {
            Thickness = 0.04f,
            Color = Brushes.Blue
        };
        
        _drawables = new DrawableCollection([_line])
        {
            IsVisible = false
        };
    }


    public IDrawableObject Drawable => _drawables;

    
    public bool IsVisible
    {
        get => _drawables.IsVisible;
        set => SetProperty(_drawables.IsVisible, value, _drawables, (m, v) => m.IsVisible = v);
    }
    
    public Brush LineColor
    {
        get => _line.Color;
        set => SetProperty(_line.Color, value, _line, (m, v) => m.Color = v);
    }
    

    public float ControlParameter
    {
        get;
        set
        {
            if (SetProperty(ref field, (float)Math.Round(value, 2) ))
            {
                UpdateLine();        
            }
        }
    }
    
    public BezierGradientMode Mode
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                UpdateLine();        
            }
        }
    } = BezierGradientMode.DeGasteljau;

    public BezierGradientMode[] Modes { get; } = Enum.GetValues<BezierGradientMode>();
    

    public void UpdatePolygon(PolygonTrain polygonTrain)
    {
        _polygonTrain = polygonTrain;
        UpdateLine();
    }
    

    private void UpdateLine()
    {
        if (_polygonTrain is null)
            return;

        switch (Mode)
        {
            case BezierGradientMode.DeGasteljau:
            {
                var (a, b) = _polygonTrain.DeCasteljauGradient(ControlParameter);
                _line.P1 = a;
                _line.P2 = b;
                break;
            }
            case BezierGradientMode.DeGasteljauUnit:
            {
                var p = _polygonTrain.DeCasteljauPoint(ControlParameter);
                var (a, b) = _polygonTrain.DeCasteljauGradient(ControlParameter);
                var v = (b - a).Normalize();

                _line.P1 = p;
                _line.P2 = p + v;
                break;
            }
            default:
            {
                var p = _polygonTrain.BernsteinPoint(ControlParameter);
                var v = _polygonTrain.BernsteinGradient(ControlParameter);
                
                _line.P1 = p;
                _line.P2 = p + v;
                break;
            }
        }
    }
    
}