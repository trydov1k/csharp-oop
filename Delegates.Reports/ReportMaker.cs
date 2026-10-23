using System.Text;

namespace Delegates.Reports;

public interface IReportFormatter
{
    public string MakeCaption(string caption);
    public string BeginList();
    public string EndList();
    public string MakeItem(string valueType, string entry);
}

public class HtmlReportFormatter : IReportFormatter
{
    public string MakeCaption(string caption)
    {
        return $"<h1>{caption}</h1>";
    }

    public string BeginList()
    {
        return "<ul>";
    }

    public string EndList()
    {
        return "</ul>";
    }

    public string MakeItem(string valueType, string entry)
    {
        return $"<li><b>{valueType}</b>: {entry}";
    }
}

public class MarkdownReportFormatter : IReportFormatter
{
    public string MakeCaption(string caption)
    {
        return $"## {caption}\n\n";
    }

    public string BeginList()
    {
        return "";
    }

    public string EndList()
    {
        return "";
    }

    public string MakeItem(string valueType, string entry)
    {
        return $" * **{valueType}**: {entry}\n\n";
    }
}

public interface IStatisticsCalculator<out TStatistics>
{
    public string Caption { get; }
    TStatistics MakeStatistics(IEnumerable<double> data);
}

public class MeanAndStdCalculator : IStatisticsCalculator<MeanAndStd>
{
    public string Caption => "Mean and Std";

    public MeanAndStd MakeStatistics(IEnumerable<double> data)
    {
        var _data = data.ToList();
        var mean = _data.Average();
        var std = Math.Sqrt(_data.Select(z => Math.Pow(z - mean, 2)).Sum() / (_data.Count - 1));

        return new MeanAndStd
        {
            Mean = mean,
            Std = std
        };
    }
}

public class MedianCalculator : IStatisticsCalculator<double>
{
    public string Caption { get; } = "Median";

    public double MakeStatistics(IEnumerable<double> data)
    {
        var list = data.OrderBy(z => z).ToList();
        if (list.Count % 2 == 0)
            return (list[list.Count / 2] + list[list.Count / 2 - 1]) / 2;

        return list[list.Count / 2];
    }
}

public class ReportMaker<TStatistic>(IReportFormatter formatter, IStatisticsCalculator<TStatistic> statisticsCalculator)
{
    public string MakeReport(IEnumerable<Measurement> measurements)
    {
        var data = measurements.ToList();
        var result = new StringBuilder();
        result.Append(formatter.MakeCaption(statisticsCalculator.Caption));
        result.Append(formatter.BeginList());
        result.Append(formatter.MakeItem("Temperature",
            statisticsCalculator.MakeStatistics(data.Select(z => z.Temperature)).ToString()));
        result.Append(formatter.MakeItem("Humidity",
            statisticsCalculator.MakeStatistics(data.Select(z => z.Humidity)).ToString()));
        result.Append(formatter.EndList());
        return result.ToString();
    }
}

public static class ReportMakerHelper
{
    public static string MeanAndStdHtmlReport(IEnumerable<Measurement> data)
    {
        return new ReportMaker<MeanAndStd>(
            new HtmlReportFormatter(),
            new MeanAndStdCalculator()
        ).MakeReport(data);
    }

    public static string MedianMarkdownReport(IEnumerable<Measurement> data)
    {
        return new ReportMaker<double>(
            new MarkdownReportFormatter(),
            new MedianCalculator()
        ).MakeReport(data);
    }

    public static string MeanAndStdMarkdownReport(IEnumerable<Measurement> measurements)
    {
        return new ReportMaker<MeanAndStd>(
            new MarkdownReportFormatter(),
            new MeanAndStdCalculator()
        ).MakeReport(measurements);
    }

    public static string MedianHtmlReport(IEnumerable<Measurement> measurements)
    {
        return new ReportMaker<double>(
            new HtmlReportFormatter(),
            new MedianCalculator()
        ).MakeReport(measurements);
    }
}