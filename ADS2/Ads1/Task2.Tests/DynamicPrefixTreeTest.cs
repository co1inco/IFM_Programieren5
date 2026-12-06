using Shouldly;

namespace Task2.Tests;


public class DynamicPrefixTreeTest
{


    [Test]
    public void Creation()
    {
        var tree = new DynamicPrefixTree([5, 3, 6, -2, 7, -10, 4, -3]);

        tree.Tree.ShouldBe([5, 8, 6, 12, 7, -3, 4, 10]);
    }
    
}