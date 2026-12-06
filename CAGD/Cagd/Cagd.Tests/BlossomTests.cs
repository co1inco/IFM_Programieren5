using Cagd.Models;
using Shouldly;

namespace Cagd.Tests;

[TestClass]
public class BlossomTests
{



    [TestMethod]
    public void Blossom_Points()
    {
        //Arrange
        PolygonTrain polygon = new([
            new Point2D(0, 0),
            new Point2D(0, 1),
            new Point2D(0, 2),
        ]);

        //Act // Assert
        polygon.BlossomPoint([0, 0]).ShouldBe(new Point2D(0, 0));
        polygon.BlossomPoint([0, 1]).ShouldBe(new Point2D(0, 1));
        polygon.BlossomPoint([1, 1]).ShouldBe(new Point2D(0, 2));
    }
    
    [TestMethod]
    public void Blossom_MidPoint()
    {
        //Arrange
        PolygonTrain polygon = new([
            new Point2D(0, 0),
            new Point2D(0, 1),
            new Point2D(0, 2),
        ]);

        //Act // Assert
        polygon.BlossomPoint([0.5f, 0.5f]).ShouldBe(new Point2D(0, 1));
    }

    
}