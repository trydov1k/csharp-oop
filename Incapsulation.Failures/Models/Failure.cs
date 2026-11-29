namespace Incapsulation.Failures.Models;

public class Failure
{
    public Failure(int typeNumber)
    {
        Type = (FailureType)typeNumber;
    }

    public FailureType Type { get; }

    public bool IsSerious => Type == FailureType.UnexpectedShutdown
                             || Type == FailureType.HardwareFailures;
}