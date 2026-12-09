using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Cagd.Helper;

public interface IObjectDragHandler
{
    void OnMoved(Vector2D translation);
}

public class DummyObjectDragHandler : IObjectDragHandler
{
    public void OnMoved(Vector2D translation)
    {
        throw new NotImplementedException();
    }
}

public class ObjectDragHandler(Action<Vector2D> onMoved) : IObjectDragHandler
{
    public void OnMoved(Vector2D translation) => onMoved(translation);
}


public class ObjectDragger
{

    public static readonly DependencyProperty ObjectDraggerProperty = DependencyProperty.RegisterAttached(
        "ObjectDragger", 
        typeof(IObjectDragHandler), 
        typeof(ObjectDragger), 
        new PropertyMetadata(
            default(IObjectDragHandler), 
            OnDragHandlerChanged
        )
    );

    public static void SetObjectDragger(DependencyObject element, IObjectDragHandler value)
    {
        element.SetValue(ObjectDraggerProperty, value);
    }

    public static IObjectDragHandler GetObjectDragger(DependencyObject element)
    {
        return (IObjectDragHandler)element.GetValue(ObjectDraggerProperty);
    }

    private static void OnDragHandlerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not UIElement element)
            return;

        if (Managers.TryGetValue(element, out var manager))
        {
            DetachManager(element, manager);
            Managers.Remove(element);
        }

        if (e.NewValue is not IObjectDragHandler newDragHandler)
            return;
        
        manager = new Manager(newDragHandler);
        Managers[element] = manager;
        AttachManager(element, manager);
    }

    private static void AttachManager(UIElement element, Manager manager)
    {
        element.MouseLeftButtonDown += manager.ElementOnMouseLeftButtonDown;
        element.MouseLeftButtonUp += manager.ElementOnMouseLeftButtonUp;
        element.MouseMove += manager.ElementOnMouseMove;
        element.LostMouseCapture += manager.ElementOnLostMouseCapture;
    }
    
    private static void DetachManager(UIElement element, Manager manager)
    {
        element.MouseLeftButtonDown -= manager.ElementOnMouseLeftButtonDown;
        element.MouseLeftButtonUp -= manager.ElementOnMouseLeftButtonUp;
        element.MouseMove -= manager.ElementOnMouseMove;
        element.LostMouseCapture -= manager.ElementOnLostMouseCapture;
    }
    
    
    private static readonly Dictionary<DependencyObject, Manager> Managers = [];
    
    private class Manager(IObjectDragHandler dragHandler)
    {
        private Point? _lastMousePosition;
        private bool _isDragging;
        
        public void ElementOnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is UIElement element)
            {
                element.CaptureMouse();
                _isDragging = true;

                _lastMousePosition = GetPosition(element, e);

                e.Handled = true;
            }
        }

        public void ElementOnMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging || e.LeftButton != MouseButtonState.Pressed || _lastMousePosition == null)
                return;

            if (sender is not UIElement ui)
                return;
            
            var currentPosition = GetPosition(ui, e);
            var delta = currentPosition - _lastMousePosition.Value;
            _lastMousePosition = currentPosition;

            // vm.MoveCanvas(new Vector2D((float)delta.X, (float)delta.Y));
            dragHandler.OnMoved(new Vector2D((float)delta.X, (float)delta.Y));
            
            e.Handled = true;
        }

        public void ElementOnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                _lastMousePosition = null;
                if (sender is UIElement element)
                {
                    element.ReleaseMouseCapture();
                }
            }
        }

        public void ElementOnLostMouseCapture(object sender, MouseEventArgs e)
        {
            _isDragging = false;
            _lastMousePosition = null;
        }

        private Point GetPosition(UIElement element, MouseEventArgs e)
        {
            var referenceElement = FindAncestor<Canvas>(element)
                                   ?? FindAncestor<Panel>(element)
                                   ?? VisualTreeHelper.GetParent(element) as IInputElement;

            if (referenceElement is IInputElement ie)
                return e.GetPosition(ie);

            throw new InvalidOperationException("No suitable coordinate container found in visual tree");
        }

        private static T? FindAncestor<T>(DependencyObject? current) where T : DependencyObject
        {
            while (current != null)
            {
                if (current is Visual or Visual3D)
                {
                    current = VisualTreeHelper.GetParent(current);
                }
                else
                {
                    current = LogicalTreeHelper.GetParent(current);
                }

                if (current is T match)
                    return match;
            }
            return null;
        }
    }
}