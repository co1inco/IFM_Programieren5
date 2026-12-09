using System.Windows.Controls;
using System.Windows.Shapes;
using Cagd.Helper;

namespace Cagd.Tests;

[TestClass]
public class ObjectDraggerTests
{
    [TestMethod]
    public void ObjectDragHandler_CallsActionWithTranslation()
    {
        Vector2D? received = null;
        var handler = new ObjectDragHandler(v => received = v);

        handler.OnMoved(new Vector2D(3f, -4f));

        Assert.IsNotNull(received);
        Assert.AreEqual(3f, received.X);
        Assert.AreEqual(-4f, received.Y);
    }

    [TestMethod]
    public void ControlPointViewModel_DragHandler_UpdatesPosition()
    {
        var cp = new ControlPointViewModel(10f, 20f);
        Assert.IsNotNull(cp.DrawablePoint.DragHandler);

        cp.DrawablePoint.DragHandler.OnMoved(new Vector2D(5f, -2f));

        Assert.AreEqual(15f, cp.Position.X);
        Assert.AreEqual(18f, cp.Position.Y);
        Assert.AreEqual(15f, cp.DrawablePoint.Position.X);
        Assert.AreEqual(18f, cp.DrawablePoint.Position.Y);
    }

    [STATestMethod]
    public void ObjectDragger_AttachedProperty_CanBeSetAndRetrieved()
    {
        var ellipse = new Ellipse();
        var handler = new ObjectDragHandler(_ => { });

        ObjectDragger.SetObjectDragger(ellipse, handler);
        var retrieved = ObjectDragger.GetObjectDragger(ellipse);

        Assert.AreSame(handler, retrieved);

        ObjectDragger.SetObjectDragger(ellipse, null!);
        Assert.IsNull(ObjectDragger.GetObjectDragger(ellipse));
    }
}
