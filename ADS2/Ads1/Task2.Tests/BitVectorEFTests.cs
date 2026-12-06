using Shouldly;

namespace Task2.Tests;


public class BitVectorEFTests
{



    [Test]
    public void Access()
    {
        // Arrange
        var vector = new BitVectorEF([1, 10, 100]);
        
        // Act 
        
        vector.Access(0).ShouldBeFalse();
        vector.Access(1).ShouldBeTrue();
        vector.Access(2).ShouldBeFalse();
        
    }
}