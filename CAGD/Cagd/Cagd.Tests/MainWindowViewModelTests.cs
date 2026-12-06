namespace Cagd.Tests;

[TestClass]
public class MainWindowViewModelTests
{
    [TestMethod]
    public void MainWindowViewModel_InitialState_IsCorrect()
    {
        var vm = new MainWindowViewModel();

        Assert.AreEqual(new Point2D(20, 20), vm.CanvasResolution);
        Assert.AreEqual(new Point2D(10, 10), vm.CanvasTransform);
        Assert.AreEqual(new Point2D(1, 1), vm.CanvasScale);
    }

    [TestMethod]
    public void MoveCanvas_TranslatesCanvasTransform()
    {
        var vm = new MainWindowViewModel();
        vm.MoveCanvas(new Vector2D(3f, -2f));

        Assert.AreEqual(13f, vm.CanvasTransform.X, 0.001f);
        Assert.AreEqual(8f, vm.CanvasTransform.Y, 0.001f);
    }

    [TestMethod]
    public void Zoom_AtCenter_ScalesAndKeepsCenterInvariant()
    {
        var vm = new MainWindowViewModel();
        // Default: CanvasTransform = (10, 10), CanvasScale = (1, 1)
        // Zoom centered at (10, 10) by 2x
        vm.Zoom(new Point2D(10f, 10f), 2f);

        Assert.AreEqual(2f, vm.CanvasScale.X, 0.001f);
        Assert.AreEqual(2f, vm.CanvasScale.Y, 0.001f);
        Assert.AreEqual(10f, vm.CanvasTransform.X, 0.001f);
        Assert.AreEqual(10f, vm.CanvasTransform.Y, 0.001f);

        // Zoom out centered at (10, 10) by 0.5x
        vm.Zoom(new Point2D(10f, 10f), 0.5f);
        Assert.AreEqual(1f, vm.CanvasScale.X, 0.001f);
        Assert.AreEqual(1f, vm.CanvasScale.Y, 0.001f);
        Assert.AreEqual(10f, vm.CanvasTransform.X, 0.001f);
        Assert.AreEqual(10f, vm.CanvasTransform.Y, 0.001f);
    }

    [TestMethod]
    public void Zoom_AtArbitraryPoint_KeepsPointInvariant()
    {
        var vm = new MainWindowViewModel();
        // Model point (5, 0) corresponds to canvas layout (15, 10) when T=(10,10), S=(1,1)
        var zoomPoint = new Point2D(15f, 10f);
        vm.Zoom(zoomPoint, 2f);

        Assert.AreEqual(2f, vm.CanvasScale.X, 0.001f);
        Assert.AreEqual(2f, vm.CanvasScale.Y, 0.001f);

        // Model point (5, 0) in new transform: 5 * 2 + CanvasTransform.X should equal 15
        var mappedX = 5f * vm.CanvasScale.X + vm.CanvasTransform.X;
        var mappedY = 0f * vm.CanvasScale.Y + vm.CanvasTransform.Y;
        Assert.AreEqual(15f, mappedX, 0.001f);
        Assert.AreEqual(10f, mappedY, 0.001f);
    }

    [TestMethod]
    public void ResetView_RestoresDefaultViewport()
    {
        var vm = new MainWindowViewModel();
        vm.MoveCanvas(new Vector2D(50f, 50f));
        vm.Zoom(new Point2D(0f, 0f), 4f);

        vm.ResetView();

        Assert.AreEqual(new Point2D(20, 20), vm.CanvasResolution);
        Assert.AreEqual(new Point2D(10, 10), vm.CanvasTransform);
        Assert.AreEqual(new Point2D(1, 1), vm.CanvasScale);
    }

    [TestMethod]
    public void CenterObject_CentersPolygonTrainInViewport()
    {
        var vm = new MainWindowViewModel();
        vm.Polygons[0].PolygonTrain.SetPoints([
            new Point2D(10, 20),
            new Point2D(20, 20),
            new Point2D(20, 10),
            new Point2D(10, 10)
        ]);

        // Object center is at (15, 15)
        vm.CenterObject();

        // Canvas center is (10, 10). With scale=1, Center (15,15) should map to (10,10)
        var renderedCenterX = 15f * vm.CanvasScale.X + vm.CanvasTransform.X;
        var renderedCenterY = 15f * vm.CanvasScale.Y + vm.CanvasTransform.Y;
        Assert.AreEqual(10f, renderedCenterX, 0.001f);
        Assert.AreEqual(10f, renderedCenterY, 0.001f);

        // Even with zoom applied:
        vm.Zoom(new Point2D(10f, 10f), 2f);
        vm.CenterObject();
        var zoomedRenderedCenterX = 15f * vm.CanvasScale.X + vm.CanvasTransform.X;
        var zoomedRenderedCenterY = 15f * vm.CanvasScale.Y + vm.CanvasTransform.Y;
        Assert.AreEqual(10f, zoomedRenderedCenterX, 0.001f);
        Assert.AreEqual(10f, zoomedRenderedCenterY, 0.001f);
    }

    [TestMethod]
    public void Zoom_ClampsAtScaleLimits()
    {
        var vm = new MainWindowViewModel();
        // Zoom in excessively
        for (int i = 0; i < 100; i++)
        {
            vm.Zoom(1.5f);
        }
        Assert.IsLessThanOrEqualTo(100.0f, vm.CanvasScale.X);

        // Zoom out excessively
        for (int i = 0; i < 100; i++)
        {
            vm.Zoom(0.5f);
        }
        Assert.IsGreaterThanOrEqualTo(0.01f, vm.CanvasScale.X);
    }
}
