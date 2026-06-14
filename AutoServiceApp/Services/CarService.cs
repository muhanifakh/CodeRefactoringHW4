using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class CarService
{
    public Car Add(List<Car> cars, Customer? owner, string make, string model,
        int year, string vin, int mileage, string licensePlate)
    {
        var car = new Car
        {
            CustomerId = owner?.Id ?? "",
            Owner = owner,
            Make = make,
            Model = model,
            Year = year,
            Vin = vin,
            Mileage = mileage,
            LicensePlate = licensePlate
        };
        cars.Add(car);
        if (owner != null)
            owner.Cars.Add(car);
        return car;
    }

    public void Update(Car car, Customer? owner, string make, string model,
        int year, string vin, int mileage, string licensePlate)
    {
        car.CustomerId = owner?.Id ?? "";
        car.Owner = owner;
        car.Make = make;
        car.Model = model;
        car.Year = year;
        car.Vin = vin;
        car.Mileage = mileage;
        car.LicensePlate = licensePlate;
    }

    public void Delete(Car car, List<Car> cars, List<Customer> customers, List<RepairOrder> orders)
    {
        cars.Remove(car);
        foreach (var c in customers)
            c.Cars.RemoveAll(x => x.Id == car.Id);
        foreach (var order in orders.Where(x => x.CarId == car.Id).ToList())
            orders.Remove(order);
    }
}