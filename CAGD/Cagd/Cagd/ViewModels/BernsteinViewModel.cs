using System.Windows.Media;
using Cagd.Helper;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Win32;

namespace Cagd.ViewModels;

public class BernsteinGraphViewModel : ObservableObject
{
    private static float SCALE = 4.0f;
    private static float THICKNESS = 0.05f;
    
    private readonly int _degree;
    private readonly DrawableCollection _parentCollection;
    private readonly DrawableCollection _lines;

    public BernsteinGraphViewModel(
        DrawableCollection parentCollection,
        int degree, int curve,
        int resolution)
    {
        _degree = degree;
        _parentCollection = parentCollection;
        _lines = new DrawableCollection();

        var color = SelectBrush(new Random(curve));
        
        // calculate graph
        float min = 0;
        float max = 1;
        float step = (max - min) / resolution;

        var x0 = 0.0f;
        var y0 = Bernstein.BernsteinWeight(degree, curve, 0);
        for (int i = 1; i < resolution; i++)
        {
            var x1 = (float)i / (float)resolution;
            var y1 = Bernstein.BernsteinWeight(degree, curve, min + step * i);
            
            var pointA = new Point2D(x0* SCALE, y0* SCALE);
            var pointB = new Point2D(x1* SCALE, y1* SCALE);

            x0 = x1;
            y0 = y1;

            var drawable = new DrawableLine(pointA, pointB)
            {
                // Color = Brushes.Blue
                // Color = SelectBrush()
                //Color = Brushes.Brown
                Color = color,
                Thickness = THICKNESS
            };
            
            _lines.Drawables.Add(drawable);
        }
        
        _parentCollection.Drawables.Add(_lines);
    }

    public bool IsVisible
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                if (field)
                {
                    if (!_parentCollection.Drawables.Contains(_lines))
                        _parentCollection.Drawables.Add(_lines);
                }
                else
                {
                    _parentCollection.Drawables.Remove(_lines);
                }
            }
        }
    } = true;

    
    private static Brush SelectBrush(Random random)
    {
        return new SolidColorBrush(Color.FromRgb(
            (byte)random.Next(0, 255),
            (byte)random.Next(0, 255),
            (byte)random.Next(0, 255)
        ));
    }
}


public class BernsteinViewModel : ObservableObject
{
    private readonly DrawableCollection _drawableCollection;

    public BernsteinViewModel()
    {
        _drawableCollection = [];
        RebuildDrawables();
    }

    public IDrawableObject Drawable => _drawableCollection;

    public bool IsVisible
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                RebuildDrawables();
            }
        }
    } = true;

    public int Degree
    {
        get;
        set
        {
            if (value < 0) value = 0;
            if (value > 10) value = 10;
            
            if (SetProperty(ref field, value))
            {
                RebuildDrawables();
            }   
        }
    } = 3;

    public BernsteinGraphViewModel[] Graphs { 
        get;
        private set => SetProperty(ref field, value);
    }
    

    private void RebuildDrawables()
    {
        _drawableCollection.Drawables.Clear();
        Graphs = [];
        
        if (Degree < 0)
            return;

        if (!IsVisible)
            return;
        
        List<BernsteinGraphViewModel> graphs = [];
        for (int i = 0; i <= Degree; i++)
        {
            var vm = new BernsteinGraphViewModel(_drawableCollection, Degree, i, 50);
            graphs.Add(vm);
        }
        Graphs = graphs.ToArray();
    } 

}