using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Cagd.ViewModels;

public partial class BezierPolygonViewModel : ObservableObject
{

    public BezierPolygonViewModel(PolygonTrain train, Point2D? position = null) : this()
    {
        PolygonTrain.LoadFrom(train);
        Position.Position = position ?? Point2D.Zero;
    }
    
    public BezierPolygonViewModel()
    {
        PolygonTrain = new PolygonTrainViewModel();
        DeCasteljau = new DeCasteljauViewModel(this);
        Bezier = new BezierCurveViewModel();
        Gradient = new BezierGradientViewModel();
        
        PolygonTrain.OnTrainChanged += (sender, train) =>
        {
            DeCasteljau.FromPolygonTrain(train);
            Bezier.UpdatePolygon(train);
            Gradient.UpdatePolygon(train);
        };

        Drawables =
        [
            DeCasteljau.DrawableCollection,
            PolygonTrain.DrawableCollection,
            Bezier.Drawable,
            Gradient.Drawable,
        ];
        
        Position = new ControlPointViewModel(0, 0);
        Position.PositionChanged += (sender, position) => Drawables.Position = position;
    }
    
    public DrawableCollection Drawables { get; }

    
    public PolygonTrainViewModel PolygonTrain { get; }
    
    public DeCasteljauViewModel DeCasteljau { get; }
    
    public BezierCurveViewModel Bezier { get; }
    
    public ControlPointViewModel Position { get; }
    
    public BezierGradientViewModel Gradient { get; }
    
    
    [RelayCommand]
    public void Load()
    {
        try
        {
            var path = Path.Combine("Resources", "Curve_1.obj");
            if (!File.Exists(path))
            {
                var appDir = AppDomain.CurrentDomain.BaseDirectory;
                path = Path.Combine(appDir, "Resources", "Curve_1.obj");
            }

            if (!File.Exists(path))
            {
                // Fallback default points if file not found
                PolygonTrain.SetPoints([
                    new Point2D(0.0f, 5.0f),
                    new Point2D(5.0f, 5.0f),
                    new Point2D(5.0f, -5.0f),
                    new Point2D(0.0f, -5.0f)
                ]);
                return;
            }

            var obj = ObjLoader.Load(path);
            if (obj.Faces.Length > 0)
            {
                var facePoints = obj.GetFacePoints(0).ToList();
                PolygonTrain.SetPoints(facePoints);
            }
            else if (obj.Points.Length > 0)
            {
                PolygonTrain.SetPoints(obj.Points);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load OBJ: {ex.Message}");
        }
    }

    [RelayCommand]
    private void AddPoint()
    {
        PolygonTrain.AddPoint();
    }

    [RelayCommand]
    private void RemovePoint()
    {
        PolygonTrain.RemovePoint(null);
    }
    
    [RelayCommand]
    private void Clear()
    {
        PolygonTrain.Clear();
    }
    
    public Point2D GetCenter() => PolygonTrain.ToPolygonTrain().GetCenter();
    
}