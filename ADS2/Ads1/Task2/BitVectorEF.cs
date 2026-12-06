namespace Task2;

public class BitVectorEF : IBitVector
{

    private readonly int _upperBitCount;
    private readonly int _lowerBitCount;
    private readonly int _maxBit;
    private readonly IBitVector _upperBits;
    private readonly IBitVector _lowerBits;
    
    public BitVectorEF(IEnumerable<uint> bits)
    {
        var orderedBits = bits.Order().ToArray();
        
        var n = orderedBits.Length;
        var m = orderedBits[^1];
        _maxBit = (int)m;
        
        // var bitCount = (int)Math.Ceiling(Math.Log2(m));
        var bitCount = m == 0 ? 1 : (int)Math.Ceiling(Math.Log2(m + 1));
        _upperBitCount = (int)Math.Ceiling(Math.Log2(n));
        _lowerBitCount = Math.Max(0, bitCount - _upperBitCount);

        var upperBits = new GrowingBitVector();
        var lowerBits = new GrowingBitVector();
        
        var upperMaxPattern = m >> _lowerBitCount;

        int index = 0;
        for (int i = 0; i <= upperMaxPattern; i++)
        {
            // while ((orderedBits[index] >> _lowerBitCount) == i)
            while (index < orderedBits.Length && (orderedBits[index] >> _lowerBitCount) == i)
            {
                for (int j = 0; j < _lowerBitCount; j++)
                    lowerBits.Push(((orderedBits[index] >> j) & 1) != 0);
                
                upperBits.Push(true);
                index++;
            }
            upperBits.Push(false);
        }

        _upperBits = BitVector.Create(upperBits);
        _lowerBits = BitVector.Create(lowerBits);
    }


    public int Length => _maxBit;

    public bool Access(int index)
    {
        if (index > _maxBit)
            return false;
        if (index < 0 || index > _maxBit)
            throw new ArgumentOutOfRangeException(nameof(index));

        var upperBucket = index >> _lowerBitCount;
        var lowerBucket = index & ((1 << _lowerBitCount+1) - 1);
        
        int upperBucketIndex = 0;
        int ub = 0;
        for (int zeroCount = 0; zeroCount < upperBucket; zeroCount++)
        {
            while (_upperBits.Access(upperBucketIndex++))
            {
                ub++;
            };
            upperBucketIndex++;
        }

        int upperBucketCount = 0;
        while (_upperBits.Access(upperBucketIndex + upperBucketCount++))
        {
            var lowerIndex = _lowerBitCount * (ub + upperBucketCount);
            var n = lowerBucket;

            var matching = true;
            for (int i = 0; i < _lowerBitCount; i++)
            {
                var bit = ((n >> i) & 1) != 0;
                if (bit != _lowerBits.Access(lowerIndex + i))
                {
                    // mismatch
                    matching = false;
                    break;
                }
                
            }

            if (matching)
            {
                // bit is set
                return true;
            }
            
        };

        return false;
    }

    public int Rank1(int index)
    {
        throw new NotImplementedException();
    }

    public int Select1(int count)
    {
        throw new NotImplementedException();
    }
}