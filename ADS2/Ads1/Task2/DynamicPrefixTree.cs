namespace Task2;

public interface IDynamicPrefixTree
{
    /// <summary>
    /// Get value at index
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    int Access(int index);
    
    /// <summary>
    /// Get sum at index
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    int Sum(int index);
    
    /// <summary>
    /// Add value to value at index
    /// </summary>
    /// <param name="index"></param>
    /// <param name="value"></param>
    void Add(int index, int value);
}

public class DynamicPrefixTree : IDynamicPrefixTree
{

    private int[] _array;

    public DynamicPrefixTree(int[] values)
    {
        if (!IsPowerOf2(values.Length))
            throw new ArgumentException("Array length must be power of 2");

        _array = values.ToArray();
        CalculatePrefixSum(_array, 0);
    }

    private static int CalculatePrefixSum(Span<int> values, int leftSiblingSum)
    {
        // Calculates the cumulative sum of all values in the array.
        // If only one value remains, the prefix sum is added to the value.
        // The left subtree always gets 0 as the prefix sum, thus its value remains unchanged / makes the sum of the subtree local.
        // The right subtree gets the prefix sum and the left subtrees sum.
        
        
        // if (values.Length == 2)
        // {
        //     var sum = values[0] + values[1] + prefixSum;
        //     values[1] = sum;
        //     return sum;
        // }

        if (values.Length == 1)
        {
            values[0] += leftSiblingSum; 
            return values[0];
        }
        
        var middle = values.Length >> 1;
        
        // left
        var leftSum = CalculatePrefixSum(values[..middle], 0);
        
        // right
        var totalSum = CalculatePrefixSum(values[middle..], leftSiblingSum + leftSum);

        return totalSum;
        // return leftSum + rightSum + prefixSum;
    }

    public IList<int> Tree => _array;
    
    
    public int Access(int index)
    {
        throw new NotImplementedException();
    }

    public int Sum(int index)
    {
        throw new NotImplementedException();
    }

    public void Add(int index, int value)
    {
        throw new NotImplementedException();
    }
    
    public static bool IsPowerOf2(int value)
    {
        return (value & (value - 1)) == 0;
    }
}