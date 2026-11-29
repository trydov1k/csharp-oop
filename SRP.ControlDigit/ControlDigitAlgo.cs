namespace SRP.ControlDigit;

public static class Extensions
{
    // Вспомогательные методы-расширения поместите в этот класс.
    // Они должны быть понятны и потенциально полезны вне контекста задачи расчета контрольных разрядов.

    public static IEnumerable<int> GetDigitsFromEnd(this long number)
    {
        if (number == 0)
            yield return 0;
        while (number > 0)
        {
            yield return (int)(number % 10);
            number /= 10;
        }
    }

    public static int ComplementToMultiple(this int value, int divisor)
    {
        var result = value % divisor;
        if (result != 0)
            result = divisor - result;
        return result;
    }
}

public static class ControlDigitAlgo
{
    public static int Upc(long number)
    {
        var digits = number.GetDigitsFromEnd();

        var sum = GetUpcWeightedSum(digits);

        return sum.ComplementToMultiple(10);
    }

    public static char Isbn10(long number)
    {
        var digits = number.GetDigitsFromEnd();

        var sum = GetIsbn10WeightedSum(digits);

        var result = sum.ComplementToMultiple(11);

        return result == 10 ? 'X' : (char)('0' + result);
    }

    public static int Luhn(long number)
    {
        var digits = number.GetDigitsFromEnd();

        var sum = GetLuhnWeightedSum(digits);

        return sum.ComplementToMultiple(10);
    }

    private static int GetUpcWeightedSum(IEnumerable<int> digits)
    {
        return digits
            .Select((digit, i) => digit * (i % 2 == 0 ? 3 : 1))
            .Sum();
    }

    private static int GetLuhnWeightedSum(IEnumerable<int> digits)
    {
        return digits
            .Select((digit, i) =>
            {
                var weightedDigit = digit * (i % 2 == 0 ? 2 : 1);
                return NormalizeLuhnDigit(weightedDigit);
            })
            .Sum();
    }

    private static int NormalizeLuhnDigit(int weightedDigit)
    {
        return weightedDigit > 9
            ? weightedDigit - 9
            : weightedDigit;
    }

    private static int GetIsbn10WeightedSum(IEnumerable<int> digits)
    {
        return digits
            .Select((digit, i) => digit * (i + 2))
            .Sum();
    }
}