namespace Delegates.PairsAnalysis;

public static class Analysis
{
    public static int FindMaxPeriodIndex(params DateTime[] data)
    {
        return data.Pairs()
            .Select(tuple => (tuple.Item2 - tuple.Item1).TotalSeconds)
            .MaxIndex();
    }

    public static double FindAverageRelativeDifference(params double[] data)
    {
        return data.Pairs()
            .Select(tuple => (tuple.Item2 - tuple.Item1) / tuple.Item1)
            .Average();
    }
}

public static class AnalysisExtensions
{
    public static IEnumerable<Tuple<TSource, TSource>> Pairs<TSource>(this IEnumerable<TSource> data)
    {
        TSource? previous = default;
        var isFirstValue = true;
        var count = 0;

        foreach (var current in data)
        {
            count++;
            if (isFirstValue)
            {
                previous = current;
                isFirstValue = false;
                continue;
            }

            yield return new Tuple<TSource, TSource>(previous, current);
            previous = current;
        }

        if (count <= 1)
            throw new InvalidOperationException();
    }

    public static int MaxIndex<TSource>(this IEnumerable<TSource> data)
        where TSource : IComparable<TSource>
    {
        var i = 0;
        TSource? max = default;
        var bestIndex = 0;

        foreach (var current in data)
        {
            if (i == 0 || current.CompareTo(max) > 0)
            {
                max = current;
                bestIndex = i;
            }

            i++;
        }

        return i == 0
            ? throw new InvalidOperationException()
            : bestIndex;
    }
}