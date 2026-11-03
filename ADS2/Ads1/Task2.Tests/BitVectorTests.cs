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
        
        v.Rank1(v.Length-1).ShouldBe(48);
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


    [Test]
    public void Select()
    {
        var v = new BitVector([0xff, 0xff]);
        
        v.Select1(1).ShouldBe(1);
        v.Select1(2).ShouldBe(2);
        v.Select1(3).ShouldBe(3);
        v.Select1(4).ShouldBe(4);
        v.Select1(5).ShouldBe(5);
        
        v.Select1(9).ShouldBe(33);
        v.Select1(10).ShouldBe(34);
        v.Select1(11).ShouldBe(35);
        v.Select1(12).ShouldBe(36);
        
        v.Select1(0).ShouldBe(-1); // not found
        v.Select1(32).ShouldBe(-1); // not found
    }
    
    
}