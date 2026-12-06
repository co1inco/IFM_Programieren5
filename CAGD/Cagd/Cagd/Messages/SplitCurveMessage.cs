namespace Cagd.Messages;

public record SplitCurveMessage(
    IReadOnlyList<Point2D> LeftPoints,
    IReadOnlyList<Point2D> RightPoints,
    object? Source = null
);