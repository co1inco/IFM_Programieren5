using System.Collections;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Cagd;

[CollectionBuilder(typeof(Builder), nameof(Builder.Create))]
public class DrawableCollection : ObservableObject, IDrawableObject, IEnumerable<IDrawableObject>
{
    private Point2D _position = Point2D.Zero;
    private ObservableCollection<IDrawableObject> _drawables = [];

    public DrawableCollection()
    {
    }

    public DrawableCollection(IEnumerable<IDrawableObject> drawables)
    {
        _drawables = new ObservableCollection<IDrawableObject>(drawables);
    }
    
    public DrawableCollection(ReadOnlySpan<IDrawableObject> drawables)
    {
        _drawables = new ObservableCollection<IDrawableObject>(drawables.ToArray());
    }

    public Point2D Position
    {
        get => _position;
        set => SetProperty(ref _position, value);
    }

    public Vector2D Offset => Vector2D.Zero;

    public ObservableCollection<IDrawableObject> Drawables
    {
        get => _drawables;
        private set => SetProperty(ref _drawables, value);
    }

    public bool IsVisible { get; set => SetProperty(ref field, value); } = true;
    
    public void SetCollection(IEnumerable<IDrawableObject> drawables)
    {
        Drawables = new ObservableCollection<IDrawableObject>(drawables);
    }

    public static class Builder
    {
        public static DrawableCollection Create(ReadOnlySpan<IDrawableObject> items) => new(items);
    }

    public IEnumerator<IDrawableObject> GetEnumerator() => _drawables.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
