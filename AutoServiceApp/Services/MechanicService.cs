using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class MechanicService
{
    public Mechanic Add(List<Mechanic> mechanics, string name, string specialization, decimal hourRate)
    {
        var m = new Mechanic { Name = name, Specialization = specialization, HourRate = hourRate };
        mechanics.Add(m);
        return m;
    }

    public void Update(Mechanic m, string name, string specialization, decimal hourRate)
    {
        m.Name = name;
        m.Specialization = specialization;
        m.HourRate = hourRate;
    }

    public void Delete(Mechanic m, List<Mechanic> mechanics, List<RepairOrder> orders)
    {
        mechanics.Remove(m);
        foreach (var order in orders.Where(o => o.AssignedMechanicId == m.Id))
        {
            order.AssignedMechanicId = "";
            order.AssignedMechanic = null;
        }
    }
}