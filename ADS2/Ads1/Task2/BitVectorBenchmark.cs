using BenchmarkDotNet.Attributes;

namespace Task2;

[MemoryDiagnoser]
public class BitVectorBenchmark
{
    private const int _size = 1_000_000;
    private const int _firstIndex = 0;
    private const int _lastIndex = _size*32 - 1;
    private int _totalBitCountLarge;
    private int _totalBitCountLarge_half;
    private BitVector _bitVector;
    
    private const int _sizeSmall = 32;
    private const int _firstIndexSmall = 0;
    private const int _lastIndexSmall = _size*32 - 1;
    private int _totalBitCountSmall;
    private int _totalBitCountSmall_half;
    private BitVector _bitVector_small;
    

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(420);
        _bitVector = new BitVector(
            Enumerable.Repeat(0, _size).Select(_ => (uint)random.Next())
        );
        _totalBitCountLarge = _bitVector.Rank1(_bitVector.Length-1);
        _totalBitCountLarge_half = _totalBitCountLarge / 2;
        
        _bitVector_small = new BitVector(
            Enumerable.Repeat(0, _sizeSmall).Select(_ => (uint)random.Next())
        );
        _totalBitCountSmall = _bitVector_small.Rank1(_bitVector_small.Length-1);
        _totalBitCountSmall_half = _totalBitCountSmall / 2;
    }

    [Benchmark]
    public bool AccessFirst_Large() => _bitVector.Access(0);
    [Benchmark]
    public bool AccessLast_Large() => _bitVector.Access(_bitVector.Length-1);
    
    [Benchmark]
    public bool AccessFirst_Small() => _bitVector_small.Access(0);
    [Benchmark]
    public bool AccessLast_Small() => _bitVector_small.Access(_bitVector_small.Length-1);
    
    
    [Benchmark]
    public int RankFirst_Large() => _bitVector.Rank1(0);
    [Benchmark]
    public int RankLast_Large() => _bitVector.Rank1(_bitVector.Length-1);
    
    [Benchmark]
    public int RankFirst_Small() => _bitVector_small.Rank1(0);
    [Benchmark]
    public int RankLast_Small() => _bitVector_small.Rank1(_bitVector_small.Length-1);
    
    
    // [Benchmark]
    // public int SelectFirst_Large() => _bitVector.Select1(1);
    // [Benchmark]
    // public int SelectLast_Large() => _bitVector.Select1(_totalBitCountLarge);
    // [Benchmark]
    // public int SelectMid_Large() => _bitVector.Select1(_totalBitCountLarge_half);
    //
    // [Benchmark]
    // public int SelectFirst_Small() => _bitVector_small.Select1(1);
    // [Benchmark]
    // public int SelectLast_Small() => _bitVector_small.Select1(_totalBitCountSmall);
    // [Benchmark]
    // public int SelectLast_Half() => _bitVector_small.Select1(_totalBitCountSmall_half);
    
}