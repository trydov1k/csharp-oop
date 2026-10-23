using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Incapsulation.Failures;

[TestFixture]
public class ReportMaker_Tests
{
    [Test]
    public void NoDevices()
    {
        var result = ReportMaker.FindDevicesFailedBeforeDateObsolete(
            10, 5, 2010,
            new int[] { },
            new int[] { },
            new object[][] { },
            new List<Dictionary<string, object>>());
        CollectionAssert.IsEmpty(result);
    }

    [Test]
    public void FilterSingleDevice()
    {
        var result = ReportMaker.FindDevicesFailedBeforeDateObsolete(
            10,
            5,
            2010,
            new[] { 0, 1, 2, 3 },
            new[] { 0, 1, 2, 3 },
            new[]
            {
                new object[] { 9, 4, 2010 },
                new object[] { 9, 4, 2010 },
                new object[] { 11, 5, 2010 },
                new object[] { 9, 4, 2010 }
            },
            new List<Dictionary<string, object>>
            {
                new()
                {
                    ["DeviceId"] = 0,
                    ["Name"] = "0"
                },
                new()
                {
                    ["DeviceId"] = 1,
                    ["Name"] = "1"
                },
                new()
                {
                    ["DeviceId"] = 2,
                    ["Name"] = "2"
                },
                new()
                {
                    ["DeviceId"] = 3,
                    ["Name"] = "3"
                }
            });

        CollectionAssert.AreEqual(new[] { "0" }, result);
    }

    [Test]
    public void FilterManyDevices()
    {
        var result = ReportMaker.FindDevicesFailedBeforeDateObsolete(
            10,
            5,
            2010,
            new[] { 0, 1, 0, 2 },
            new[] { 0, 1, 2, 3 },
            new[]
            {
                new object[] { 9, 5, 2010 },
                new object[] { 1, 6, 2009 },
                new object[] { 9, 5, 2010 },
                new object[] { 19, 5, 2010 }
            },
            new List<Dictionary<string, object>>
            {
                new()
                {
                    ["DeviceId"] = 0,
                    ["Name"] = "Device A"
                },
                new()
                {
                    ["DeviceId"] = 1,
                    ["Name"] = "Device B"
                },
                new()
                {
                    ["DeviceId"] = 2,
                    ["Name"] = "Device C"
                },
                new()
                {
                    ["DeviceId"] = 3,
                    ["Name"] = "Device D"
                }
            });

        CollectionAssert.AreEqual(new[] { "Device A", "Device C" }, result);
    }
}