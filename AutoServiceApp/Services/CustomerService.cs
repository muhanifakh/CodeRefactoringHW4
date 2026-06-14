using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class CustomerService
{
    public Customer Add(List<Customer> customers, string name, string phone, string email, string address)
    {
        var c = new Customer { Name = name, Phone = phone, Email = email, Address = address };
        customers.Add(c);
        return c;
    }

    public void Update(Customer customer, List<RepairOrder> orders,
        string name, string phone, string email, string address)
    {
        customer.Name = name;
        customer.Phone = phone;
        customer.Email = email;
        customer.Address = address;
        foreach (var order in orders.Where(x => x.CustomerId == customer.Id))
            order.Customer = customer;
    }

    public void Delete(Customer customer, List<Customer> customers, List<Car> cars, List<RepairOrder> orders)
    {
        customers.Remove(customer);
        foreach (var car in cars.Where(x => x.CustomerId == customer.Id).ToList())
            cars.Remove(car);
        foreach (var order in orders.Where(x => x.CustomerId == customer.Id).ToList())
            orders.Remove(order);
    }
}