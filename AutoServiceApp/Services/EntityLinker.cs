using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class EntityLinker
{
    public void RelinkEverything(List<Customer> customers, List<Car> cars,
        List<RepairOrder> orders, List<Mechanic> mechanics)
    {
        foreach (var c in customers)
            c.Cars = cars.Where(x => x.CustomerId == c.Id).ToList();

        foreach (var car in cars)
            car.Owner = customers.FirstOrDefault(x => x.Id == car.CustomerId);

        foreach (var order in orders)
        {
            order.Customer = customers.FirstOrDefault(x => x.Id == order.CustomerId);
            order.Car = cars.FirstOrDefault(x => x.Id == order.CarId);
            order.AssignedMechanic = mechanics.FirstOrDefault(x => x.Id == order.AssignedMechanicId);
        }

        foreach (var m in mechanics)
            m.AssignedOrderIds = orders.Where(x => x.AssignedMechanicId == m.Id).Select(x => x.Id).ToList();
    }
}