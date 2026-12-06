namespace Task2;

public interface IBitVector
{
    int Length { get; }
    
    bool Access(int index);
    int Rank1(int index);
    int Select1(int count);
}

public interface IBitVectorCreator
{
    static abstract IBitVector Create(IBitVector bitVector);
}