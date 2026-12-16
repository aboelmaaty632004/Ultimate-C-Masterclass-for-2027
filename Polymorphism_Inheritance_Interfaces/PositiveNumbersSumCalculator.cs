public class PositiveNumbersSumCalculator
{
    public int Calculate(List<int> numbers)
    {
        int sum = 0;
        foreach (var number in numbers)
        {
            if (number > 0)
            {
                sum += number;
            }
        }
        return sum;
    }
}