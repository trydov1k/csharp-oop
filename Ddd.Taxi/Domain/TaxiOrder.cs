using System.Globalization;
using System.Text;
using Ddd.Taxi.Infrastructure;

namespace Ddd.Taxi.Domain;

// In real application it would be the place where database is used to find driver by its Id.
// But in this exercise it is just a mock to simulate database
public class DriversRepository
{
    public Driver GetDriverById(int driverId)
    {
        if (driverId == 15)
            return new Driver(
                driverId,
                new PersonName("Drive", "Driverson"),
                new Car("Baklazhan", "Lada sedan", "A123BT 66"));

        throw new Exception("Unknown driver id " + driverId);
    }
}

public class TaxiApi : ITaxiApi<TaxiOrder>
{
    private readonly Func<DateTime> currentTime;
    private readonly DriversRepository driversRepo;
    private int idCounter;

    public TaxiApi(DriversRepository driversRepo, Func<DateTime> currentTime)
    {
        this.driversRepo = driversRepo;
        this.currentTime = currentTime;
    }

    public TaxiOrder CreateOrderWithoutDestination(string firstName, string lastName, string street, string building)
    {
        return TaxiOrder.CreateOrderWithoutDestination(
            firstName, lastName, street, building, currentTime, ref idCounter);
    }

    public void UpdateDestination(TaxiOrder order, string street, string building)
    {
        order.UpdateDestination(new Address(street, building));
    }

    public void AssignDriver(TaxiOrder order, int driverId)
    {
        var driver = driversRepo.GetDriverById(driverId);

        order.AssignDriver(driver);
    }

    public void UnassignDriver(TaxiOrder order)
    {
        order.UnassignDriver();
    }

    public string GetDriverFullInfo(TaxiOrder order)
    {
        return order.GetDriverFullInfo();
    }

    public string GetShortOrderInfo(TaxiOrder order)
    {
        return order.GetShortOrderInfo();
    }

    public void Cancel(TaxiOrder order)
    {
        order.Cancel();
    }

    public void StartRide(TaxiOrder order)
    {
        order.StartRide();
    }

    public void FinishRide(TaxiOrder order)
    {
        order.FinishRide();
    }
}

public sealed class Car( /*Color carColor,*/ string color, string carModel, string carPlateNumber) : ValueType<Car>
{
    //public Color CarColor { get; private set; } = carColor;
    public string CarColor { get; } = color;
    public string CarModel { get; } = carModel;
    public string CarPlateNumber { get; } = carPlateNumber;
}

public sealed class Driver(int driverId, PersonName driverName, Car driverCar) : Entity<int>(driverId)
{
    public int DriverId { get; } = driverId;

    public PersonName DriverName { get; } = driverName;

    public Car Car { get; } = driverCar;
}

public static class PersonNameExtensions
{
    public static string FormatName(this PersonName name)
    {
        if (name is null)
            return "";

        var formatedName = new StringBuilder();

        if (name.FirstName is not null)
            formatedName.Append(name.FirstName).Append(' ');

        if (name.LastName is not null)
            formatedName.Append(name.LastName);

        return formatedName.ToString();
    }
}

public static class AddressExtensions
{
    public static string FormatAddress(this Address address)
    {
        if (address is null)
            return "";

        var formatedAddress = new StringBuilder();

        if (address.Street is not null)
            formatedAddress.Append(address.Street).Append(' ');

        if (address.Building is not null)
            formatedAddress.Append(address.Building);

        return formatedAddress.ToString();
    }
}

public class TaxiOrder(int id, Func<DateTime> currentTime) : Entity<int>(id)
{
    public int Id { get; } = id;
    public Driver Driver { get; private set; }
    public PersonName ClientName { get; private set; }
    public DateTime DriverAssignmentTime { get; private set; }
    public Address Start { get; private set; }
    public DateTime StartRideTime { get; private set; }
    public Address Destination { get; private set; }
    public DateTime FinishRideTime { get; private set; }
    public DateTime CreationTime { get; private set; }
    public DateTime CancelTime { get; private set; }
    public TaxiOrderStatus Status { get; private set; }

    public static TaxiOrder CreateOrderWithoutDestination(
        string firstName, string lastName, string street,
        string building, Func<DateTime> currentTime, ref int idCounter)
    {
        var client = new PersonName(firstName, lastName);

        var start = new Address(street, building);

        return
            new TaxiOrder(idCounter++, currentTime)
            {
                Start = start,
                ClientName = client,
                CreationTime = currentTime()
            };
    }

    public void UpdateDestination(Address address)
    {
        Destination = address;
    }

    public void AssignDriver(Driver driver)
    {
        if (Driver is not null)
            throw new InvalidOperationException();
        Driver = driver;
        DriverAssignmentTime = currentTime();
        Status = TaxiOrderStatus.WaitingCarArrival;
    }

    public void UnassignDriver()
    {
        if (Driver is null)
            throw new InvalidOperationException("Order WaitingForDriver yet");

        if (Status == TaxiOrderStatus.InProgress)
            throw new InvalidOperationException("Order was started");

        Driver = null;
        Status = TaxiOrderStatus.WaitingForDriver;
    }

    public string GetDriverFullInfo()
    {
        if (Status == TaxiOrderStatus.WaitingForDriver)
            return null;

        return string.Join(" ",
            "Id: " + Driver.DriverId,
            "DriverName: " + Driver.DriverName.FormatName(),
            "Color: " + Driver.Car.CarColor,
            "CarModel: " + Driver.Car.CarModel,
            "PlateNumber: " + Driver.Car.CarPlateNumber);
    }

    public string GetShortOrderInfo()
    {
        return string.Join(" ",
            "OrderId: " + Id,
            "Status: " + Status,
            "Client: " + ClientName.FormatName(),
            "Driver: " + Driver?.DriverName.FormatName(),
            "From: " + Start.FormatAddress(),
            "To: " + Destination.FormatAddress(),
            "LastProgressTime: " +
            GetLastProgressTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
    }

    private DateTime GetLastProgressTime()
    {
        if (Status == TaxiOrderStatus.WaitingForDriver) return CreationTime;
        if (Status == TaxiOrderStatus.WaitingCarArrival) return DriverAssignmentTime;
        if (Status == TaxiOrderStatus.InProgress) return StartRideTime;
        if (Status == TaxiOrderStatus.Finished) return FinishRideTime;
        if (Status == TaxiOrderStatus.Canceled) return CancelTime;
        throw new NotSupportedException(Status.ToString());
    }

    public void Cancel()
    {
        // if (Driver is null)
        //     throw new InvalidOperationException("Order WaitingForDriver yet");

        if (Status == TaxiOrderStatus.InProgress)
            throw new InvalidOperationException("Order was started");

        Status = TaxiOrderStatus.Canceled;
        CancelTime = currentTime();
    }

    public void StartRide()
    {
        if (Driver is null)
            throw new InvalidOperationException("Order WaitingForDriver yet");

        Status = TaxiOrderStatus.InProgress;
        StartRideTime = currentTime();
    }

    public void FinishRide()
    {
        if (Driver is null)
            throw new InvalidOperationException("Order WaitingForDriver yet");

        if (Status != TaxiOrderStatus.InProgress)
            throw new InvalidOperationException("Order was not started");

        Status = TaxiOrderStatus.Finished;
        FinishRideTime = currentTime();
    }
}