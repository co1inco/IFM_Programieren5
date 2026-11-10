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
        
        var bitCount = (int)Math.Ceiling(Math.Log2(m));
        _upperBitCount = (int)Math.Ceiling(Math.Log2(n));
        _lowerBitCount = bitCount - _upperBitCount;

        var upperBits = new GrowingBitVector();
        var lowerBits = new GrowingBitVector();
        
        var upperMaxPattern = (1 << _upperBitCount) + ((1 << _upperBitCount) - 1);

        int index = 0;
        for (int i = 0; i <= upperMaxPattern; i++)
        {
            while ((orderedBits[index] >> _lowerBitCount) == i)
            {
                for (int j = 0; j < _lowerBitCount; j++)
                    lowerBits.Push(((orderedBits[index] >> j) & 1) != 0);
                
                upperBits.Push(true);
                index++;
            }
            upperBits.Push(false);
        }

        _upperBits = upperBits;
        _lowerBits = lowerBits;
    }
    
    
    public bool Access(int index)
    {
        if (index < 0 || index > _maxBit)
            throw new ArgumentOutOfRangeException(nameof(index));
        
        
        
        throw new NotImplementedException();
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