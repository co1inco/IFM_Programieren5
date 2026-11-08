using BenchmarkDotNet.Attributes;

namespace Task2;

[MemoryDiagnoser]
[ShortRunJob]
public class BitVectorBenchmark
{
    // private const int _size = 1_000_000;
    // private const int _firstIndex = 0;
    // private const int _lastIndex = _size*32 - 1;
    // private int _totalBitCountLarge;
    // private int _totalBitCountLarge_half;
    // private BitVector _bitVector;
    //
    // private const int _sizeSmall = 32;
    // private const int _firstIndexSmall = 0;
    // private const int _lastIndexSmall = _size*32 - 1;
    // private int _totalBitCountSmall;
    // private int _totalBitCountSmall_half;
    // private BitVector _bitVector_small;
    
    [Params(100, 1_000, 10_000, 100_000, 1_000_000)]
    public int Size;
    
    private BitVector _bitVector;
    private int _targetCountMid;
    private int _targetIndexMid;

    
    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(420);
        _bitVector = new BitVector(
            Enumerable.Repeat(0, Size).Select(_ => (uint)random.Next())
        );

        _targetIndexMid = _bitVector.Length / 2;
        var totalRank = _bitVector.Rank1(_bitVector.Length - 1);
        _targetCountMid = totalRank / 2;
    }

    [Benchmark]
    public bool Access() => _bitVector.Access(_targetIndexMid);

    [Benchmark]
    public int Rank1() => _bitVector.Rank1(_targetIndexMid);

    [Benchmark]
    public int Select1() => _bitVector.Select1(_targetCountMid);
    
}