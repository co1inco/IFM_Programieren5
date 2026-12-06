namespace Cagd;

public interface IBezierViewModel
{
    public bool ShowSegment { get; set; }
    public float CurveParameter { get; set; }
    public DrawableCollection DrawableCollection { get; } 
}