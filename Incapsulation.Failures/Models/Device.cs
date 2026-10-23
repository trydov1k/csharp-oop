namespace Incapsulation.Failures.Models;

public class Device
{
    public Device(int deviceId, string name)
    {
        DeviceId = deviceId;
        Name = name;
    }

    public int DeviceId { get; set; }
    public string Name { get; set; }
}