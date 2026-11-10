namespace Task2;

public interface IBitVector
{
    bool Access(int index);
    int Rank1(int index);
    int Select1(int count);
}