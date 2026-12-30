using System.Diagnostics;

namespace Memory.Timers;

public static class Timer
{
    public static TimerScope Start(StringWriter writer, string name = "*")
    {
        return new TimerScope(writer, name, 0);
    }
}

public class TimerScope(StringWriter writer, string name, int level) : IDisposable
{
    private readonly List<TimerScope> _children = [];
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private long ElapsedMilliseconds => _stopwatch.ElapsedMilliseconds;
    private long RestTime => ElapsedMilliseconds - _children.Sum(child => child.ElapsedMilliseconds);

    public void Dispose()
    {
        _stopwatch.Stop();

        if (level == 0)
            WriteReport();
    }

    public TimerScope StartChildTimer(string childName)
    {
        var child = new TimerScope(writer, childName, level + 1);
        _children.Add(child);
        return child;
    }

    private void WriteReport()
    {
        writer.Write(FormatReportLine(name, level, ElapsedMilliseconds));

        foreach (var child in _children)
            child.WriteReport();

        if (_children.Count > 0)
            writer.Write(FormatReportLine("Rest", level + 1, RestTime));
    }

    // Use this method in your solution to fit report formatting requirements from the tests
    private static string FormatReportLine(string name, int level, long value)
    {
        var intro = new string(' ', level * 4) + name;
        return $"{intro,-20}: {value}\n";
    }
}