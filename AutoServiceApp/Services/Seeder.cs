namespace AutoServiceApp.Services;

public class Seeder
{
    public void Seed(AutoServiceManager manager)
    {
        var c1 = manager.AddCustomer("John Parker", "+1 555 100-20-30", "john@example.com", "12 Market Street");
        var c2 = manager.AddCustomer("Anna Stone", "+1 555 555-44-33", "anna@example.com", "45 Lake Avenue");
        var car1 = manager.AddCar(c1, "Toyota", "Camry", 2018, "JTNB11HK303000001", 87000, "ABC123");
        manager.AddCar(c2, "Kia", "Rio", 2021, "Z94CB41ABMR000002", 43000, "MOR777");
        var m1 = manager.AddMechanic("Sam Miller", "engine", 1200);
        manager.AddMechanic("Owen Lane", "electrical", 1500);
        manager.AddPart("Oil filter", "OF-100", 650, 12);
        manager.AddPart("Brake pads", "BR-500", 3200, 5);
        var order = manager.CreateOrder(c1, car1, "Knock on startup, diagnostics required", m1, "Diagnostics", "card");
        manager.AddWorkToOrder(order, "Computer diagnostics", 1.5, 2500);
        manager.SaveAll();
    }
}