namespace Task2;

public class GrowingBitVector : IBitVector
{
    private List<uint> _bits = [];
    private int _currentSize = 0;
    
    
    public void Push(bool value)
    {
        var (index, byteIndex) = GetAddress(_currentSize);
        
        if (index == _bits.Count)
        {
            _bits.Add(0);
        }
        
        _bits[index] |= (uint)((value ? 1 : 0) << byteIndex);
        _currentSize++;
    }


    public int Length => _currentSize;

    public bool Access(int index)
    {
        var (ii, bi) = GetAddress(_currentSize);
     
        if (ii > _bits.Count)
            throw new ArgumentOutOfRangeException();
            
        return ((_bits[ii] >> bi) & 1) == 1;
    }

    public int Rank1(int index)
    {
        throw new NotImplementedException();
    }

    public int Select1(int count)
    {
        throw new NotImplementedException();
    }
    
    private (int IntIndex, int ByteIndex) GetAddress(int index) => (index >> 5, index & 0x1F);
}