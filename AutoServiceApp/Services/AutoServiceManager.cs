using AutoServiceApp.Helpers;
using AutoServiceApp.Models;
using AutoServiceApp.Storage;

namespace AutoServiceApp.Services;

public class AutoServiceManager
{
    public List<Customer> Customers { get; set; } = new();
    public List<Car> Cars { get; set; } = new();
    public List<RepairOrder> Orders { get; set; } = new();
    public List<Part> Parts { get; set; } = new();
    public List<Mechanic> Mechanics { get; set; } = new();

    public JsonFileStore<Customer> CustomerStore { get; set; } = new();
    public JsonFileStore<Car> CarStore { get; set; } = new();
    public JsonFileStore<RepairOrder> OrderStore { get; set; } = new();
    public JsonFileStore<Part> PartStore { get; set; } = new();
    public JsonFileStore<Mechanic> MechanicStore { get; set; } = new();

    public OrderStatusHelper StatusHelper { get; set; } = new();
    public ReportService ReportService { get; set; } = new();
    public NotificationService NotificationService { get; set; } = new();
    public CostCalculator CostCalculator { get; set; } = new();
    public EntityLinker Linker { get; set; } = new();

    private readonly CustomerService _customers = new();
    private readonly CarService _cars = new();
    private readonly MechanicService _mechanics = new();
    private readonly PartService _parts = new();
    private readonly OrderService _orders;

    public SmsNotifier SmsNotifier => NotificationService.SmsNotifier;
    public EmailSender EmailSender => NotificationService.EmailSender;
    public List<string> Notifications => NotificationService.Notifications;

    public AutoServiceManager()
    {
        _orders = new OrderService(CostCalculator, NotificationService, StatusHelper);
    }

    public void Load()
    {
        Customers = CustomerStore.Load("customers.json");
        Cars = CarStore.Load("cars.json");
        Orders = OrderStore.Load("orders.json");
        Parts = PartStore.Load("parts.json");
        Mechanics = MechanicStore.Load("mechanics.json");
        RelinkEverything();
        if (Customers.Count == 0 && Cars.Count == 0 && Mechanics.Count == 0)
            new Seeder().Seed(this);
    }

    public void SaveAll()
    {
        CustomerStore.Save("customers.json", Customers);
        CarStore.Save("cars.json", Cars);
        OrderStore.Save("orders.json", Orders);
        PartStore.Save("parts.json", Parts);
        MechanicStore.Save("mechanics.json", Mechanics);
    }

    public void RelinkEverything() => Linker.RelinkEverything(Customers, Cars, Orders, Mechanics);

    public Customer AddCustomer(string name, string phone, string email, string address)
    {
        var c = _customers.Add(Customers, name, phone, email, address);
        SaveAll();
        return c;
    }

    public void UpdateCustomer(Customer customer, string name, string phone, string email, string address)
    {
        _customers.Update(customer, Orders, name, phone, email, address);
        SaveAll();
    }

    public void DeleteCustomer(Customer customer)
    {
        _customers.Delete(customer, Customers, Cars, Orders);
        SaveAll();
    }

    public Car AddCar(Customer? owner, string make, string model, int year, string vin, int mileage, string licensePlate)
    {
        var car = _cars.Add(Cars, owner, make, model, year, vin, mileage, licensePlate);
        SaveAll();
        return car;
    }

    public void UpdateCar(Car car, Customer? owner, string make, string model, int year, string vin, int mileage, string licensePlate)
    {
        _cars.Update(car, owner, make, model, year, vin, mileage, licensePlate);
        RelinkEverything();
        SaveAll();
    }

    public void DeleteCar(Car car)
    {
        _cars.Delete(car, Cars, Customers, Orders);
        SaveAll();
    }

    public Mechanic AddMechanic(string name, string specialization, decimal hourRate)
    {
        var m = _mechanics.Add(Mechanics, name, specialization, hourRate);
        SaveAll();
        return m;
    }

    public void UpdateMechanic(Mechanic m, string name, string specialization, decimal hourRate)
    {
        _mechanics.Update(m, name, specialization, hourRate);
        SaveAll();
    }

    public void DeleteMechanic(Mechanic m)
    {
        _mechanics.Delete(m, Mechanics, Orders);
        SaveAll();
    }

    public Part AddPart(string name, string article, decimal price, int stock)
    {
        var p = _parts.Add(Parts, name, article, price, stock);
        SaveAll();
        return p;
    }

    public void UpdatePart(Part part, string name, string article, decimal price, int stock)
    {
        _parts.Update(part, name, article, price, stock);
        SaveAll();
    }

    public void DeletePart(Part p)
    {
        _parts.Delete(p, Parts);
        SaveAll();
    }

    public RepairOrder CreateOrder(Customer? customer, Car? car, string description, Mechanic? mechanic, string status, string paymentMethod)
    {
        var order = _orders.Create(Orders, customer, car, description, mechanic, status, paymentMethod);
        SaveAll();
        return order;
    }

    public void UpdateOrder(RepairOrder order, Customer? customer, Car? car, string description, Mechanic? mechanic, string status, decimal cost, string paymentMethod)
    {
        _orders.Update(order, Parts, customer, car, description, mechanic, status, cost, paymentMethod);
        RelinkEverything();
        SaveAll();
    }

    public void ChangeOrderStatus(RepairOrder order, string newStatus, string notificationType)
    {
        _orders.ChangeStatus(order, Parts, newStatus, notificationType);
        SaveAll();
    }

    public void AddWorkToOrder(RepairOrder order, string name, double hours, decimal cost)
    {
        _orders.AddWork(order, Parts, name, hours, cost);
        SaveAll();
    }

    public bool UsePartForOrder(RepairOrder order, Part part, int qty)
    {
        var ok = _orders.UsePart(order, part, qty);
        if (ok)
            SaveAll();
        return ok;
    }

    public decimal CalculateOrderCost(RepairOrder order, bool final, string paymentMethod)
        => CostCalculator.CalculateOrderCost(order, Parts, final, paymentMethod);

    public string BuildOrderDetails(RepairOrder order) => _orders.BuildDetails(order);

    public List<RepairOrder> GetOrdersForMechanic(Mechanic m) => _orders.GetForMechanic(m, Orders);

    public void NotifyAboutStatus(RepairOrder order, string type) => NotificationService.NotifyAboutStatus(order, type);

    public string BuildReports(DateTime from, DateTime to)
    {
        return ReportService.BuildRevenueReport(Orders, from, to) + "\n"
            + ReportService.BuildPopularWorks(Orders) + "\n\n"
            + ReportService.BuildMechanicsLoad(Mechanics, Orders) + "\n"
            + ReportService.BuildPartsStock(Parts);
    }
}