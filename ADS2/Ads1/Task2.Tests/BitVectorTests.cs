using Shouldly;

namespace Task2.Tests;

public class BitVectorTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Test1()
    {
        Assert.Pass();
    }

    [Test]
    public void EmptyVector()
    {
        var v = new BitVector(128);
        
        v.Rank1(0).ShouldBe(0);
        v.Rank1(31).ShouldBe(0);
        v.Rank1(32).ShouldBe(0);
        v.Rank1(63).ShouldBe(0);
        v.Rank1(127).ShouldBe(0);
    }
    
    [Test]
    public void FullVector()
    {
        var v = new BitVector([0xffffffff, 0xffffffff, 0xffffffff]);
        
        // first block
        v.Rank1(0).ShouldBe(1);
        v.Rank1(31).ShouldBe(32);
        // second block
        v.Rank1(32).ShouldBe(33);
        v.Rank1(63).ShouldBe(64);
        // third block
        v.Rank1(64).ShouldBe(65);
        v.Rank1(95).ShouldBe(96);
    }
    
    [Test]
    public void HalfVector_55()
    {
        var v = new BitVector([0x55555555, 0x55555555, 0x55555555]);
        
        // first block
        v.Rank1(0).ShouldBe(1);
        v.Rank1(31).ShouldBe(16);
        // second block
        v.Rank1(32).ShouldBe(17);
        v.Rank1(63).ShouldBe(32);
        // third block
        v.Rank1(64).ShouldBe(33);
        v.Rank1(95).ShouldBe(48);
    }
    
    [Test]
    public void HalfVector_AA()
    {
        var v = new BitVector([0xAAAAAAAA, 0xAAAAAAAA, 0xAAAAAAAA]);
        
        // first block
        v.Rank1(0).ShouldBe(0);
        v.Rank1(31).ShouldBe(16);
        // second block
        v.Rank1(32).ShouldBe(16);
        v.Rank1(63).ShouldBe(32);
        // third block
        v.Rank1(64).ShouldBe(32);
        v.Rank1(95).ShouldBe(48);
    }

    [Test]
    public void Set_1()
    {
        var v = BitVector.CreateBlocks(2);
        
        v.Set(0);
        
        v.Rank1(0).ShouldBe(1);
        v.Rank1(1).ShouldBe(1);
        v.Rank1(63).ShouldBe(1);
    }
    
    [Test]
    public void Set_0()
    {
        var v = new BitVector([0xffffffff, 0xffffffff]);
        
        v.Reset(0);
        
        v.Rank1(0).ShouldBe(0);
        v.Rank1(1).ShouldBe(1);
        v.Rank1(63).ShouldBe(63);
    }
    
    
}