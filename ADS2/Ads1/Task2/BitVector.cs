using System.Numerics;

namespace Task2;

public class BitVector : IBitVector, IBitVectorCreator
{
    private const int BlockSize = 32;
    private List<(uint Bits, int CumulativeCount)> _bits = [];

    public BitVector()
    {
        
    }
    
    public BitVector(int size)
    {
        _bits = Enumerable.Repeat(((uint)0, 0), size / BlockSize + 1).ToList();
    }

    public BitVector(IEnumerable<uint> bitBlocks)
    {
            _bits = CalculateBlocks(bitBlocks).ToList();
    }

    public static BitVector CreateBlocks(int count) => new BitVector(count * BlockSize);
    
    /// <summary>
    /// Get the value of the bit at the given index.
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public bool Access(int index)
    {
        var (i, b) = GetAddress(index);
        return ((_bits[i].Bits) >> (b & 0x01)) != 0;
    }

    public void Set(int index, bool state = true)
    {
        if (Access(index) == state)
            return;

        var (i, b) = GetAddress(index);

        // The time constraints are only for reading operations. So the time complexity is hidden away in the Set method.
        if (state)
        {
            _bits[i] = (_bits[i].Bits | (0x01U << b), _bits[i].CumulativeCount + 1);
            for (int j = i+1 ; j < _bits.Count; j++)
                _bits[j] = (_bits[j].Bits, _bits[j].CumulativeCount + 1);
        }
        else
        {
            _bits[i] = (_bits[i].Bits & ~(0x01U << b), _bits[i].CumulativeCount - 1);
            for (int j = i+1 ; j < _bits.Count; j++)
                _bits[j] = (_bits[j].Bits, _bits[j].CumulativeCount - 1);
        }
    }
    
    public void Reset(int index) => Set(index, false);
    
    public int Length => _bits.Count * 32;
    
    
    /// <summary>
    /// Get the number of 1s in the bit vector up to and including the given index.
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public int Rank1(int index)
    {
        var (i, b) = GetAddress(index);
        
        var prevCount = i > 0 ? _bits[i-1].CumulativeCount : 0;
        
        var mask = (0x01U << b) | (0x01U << b) - 1; // create bit mask (index bit + all bits before it)
        
        return BitOperations.PopCount(_bits[i].Bits & mask) + prevCount;
    }


    /// <summary>
    /// Get the index of the count'th 1 in the bit vector.
    /// </summary>
    /// <param name="count"></param>
    /// <returns></returns>
    public int Select1(int count)
    {
        if (_bits.Count == 0)
            return 0;

        var blockIndex = FindSelect1Block(count);
        if (blockIndex < 0)
            return -1;

        var indexBase = blockIndex * 32;

        var blockCount = _bits[blockIndex].CumulativeCount;
        var block = _bits[blockIndex].Bits;
        for (var i = 0; i < BlockSize; i++)
        {
            var bitIndex = BlockSize - i;
            var bit = ((block >> (bitIndex)) & 0x01) != 0;

            if (bit)
            {   
                if (blockCount == count)
                    return indexBase + bitIndex;
                blockCount--;
            }
        }

        return 0;
    }

    private int FindSelect1Block(int count)
    {
        var first = 0;
        var last = _bits.Count;
        var mid = _bits.Count / 2;

        while (mid >= first && last > mid)
        {
            var prevCount = mid > 0 ? _bits[mid - 1].CumulativeCount : 0;
            
            if (_bits[mid].CumulativeCount >= count && prevCount < count)
                return mid;

            if (_bits[mid].CumulativeCount > count)
            {
                last = mid;
                mid = (last - first) / 2 + first;
            }
            else
            {
                first = mid + 1;
                mid = (last - first) / 2 + first;
            }
        }

        return -1;
    }
    
    
    
    private (int Index, int Byte) GetAddress(int index) => (index >> 5, index & 0x1F);


    private IEnumerable<(uint, int)> CalculateBlocks(IEnumerable<uint> bitBlocks)
    {
        int cumulativeCount = 0;
        foreach (var bitBlock in bitBlocks)
        {
            cumulativeCount += BitOperations.PopCount(bitBlock);
            yield return (bitBlock, cumulativeCount);
        }
    }

    public static IBitVector Create(IBitVector bitVector)
    {
        return new BitVector(ToBlocks(bitVector));
    }

    public static IEnumerable<uint> ToBlocks(IBitVector bitVector)
    {
        uint block = 0;
        var index = 0;

        while (index < bitVector.Length)
        {
            for (var i = 0; i < 32; i++)
            {
                var i1 = index + i;
                if (i1 >= bitVector.Length)
                    break;

                block |= (uint)(bitVector.Access(i1) ? 1 : 0) << i;
            }
            index += 32;
            yield return block;
        }
    }
 }