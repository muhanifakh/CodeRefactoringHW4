using System.Text;
using AutoServiceApp.Helpers;
using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class OrderService
{
	private readonly CostCalculator _cost;
	private readonly NotificationService _notifications;
	private readonly OrderStatusHelper _statusHelper;

	public OrderService(CostCalculator cost, NotificationService notifications, OrderStatusHelper statusHelper)
	{
		_cost = cost;
		_notifications = notifications;
		_statusHelper = statusHelper;
	}

	public RepairOrder Create(List<RepairOrder> orders, Customer? customer, Car? car,
		string description, Mechanic? mechanic, string status, string paymentMethod)
	{
		var order = new RepairOrder
		{
			OrderNumber = "RO-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"),
			CustomerId = customer?.Id ?? "",
			CarId = car?.Id ?? "",
			Customer = customer,
			Car = car,
			ProblemDescription = description,
			AssignedMechanicId = mechanic?.Id ?? "",
			AssignedMechanic = mechanic,
			Status = status,
			PaymentMethod = paymentMethod,
			Cost = 0
		};
		order.StatusHistory.Add($"{DateTime.Now:g}: order created with status {status}");
		orders.Add(order);
		if (mechanic != null)
			mechanic.AssignedOrderIds.Add(order.Id);
		return order;
	}

	public void Update(RepairOrder order, List<Part> parts, Customer? customer, Car? car,
		string description, Mechanic? mechanic, string status, decimal cost, string paymentMethod)
	{
		order.CustomerId = customer?.Id ?? "";
		order.CarId = car?.Id ?? "";
		order.Customer = customer;
		order.Car = car;
		order.ProblemDescription = description;
		order.AssignedMechanicId = mechanic?.Id ?? "";
		order.AssignedMechanic = mechanic;
		order.PaymentMethod = paymentMethod;
		order.Cost = cost;
		if (order.Status != status)
			ChangeStatus(order, parts, status, "both");
	}

	public void ChangeStatus(RepairOrder order, List<Part> parts, string newStatus, string notificationType)
	{
		_statusHelper.MarkStatus(order, newStatus);
		if (newStatus == "Ready")
			order.Cost = _cost.CalculateOrderCost(order, parts, true, order.PaymentMethod);
		if (order.AssignedMechanic != null && !order.AssignedMechanic.AssignedOrderIds.Contains(order.Id))
			order.AssignedMechanic.AssignedOrderIds.Add(order.Id);
		_notifications.NotifyAboutStatus(order, notificationType);
	}

	public void AddWork(RepairOrder order, List<Part> parts, string name, double hours, decimal cost)
	{
		order.Works.Add(new RepairWork { Name = name, Hours = hours, Cost = cost });
		order.Cost = _cost.CalculateOrderCost(order, parts, false, order.PaymentMethod);
	}

	public bool UsePart(RepairOrder order, Part part, int qty)
	{
		if (part.Stock < qty)
			return false;

		part.Stock -= qty;
		for (var i = 0; i < qty; i++)
			order.UsedPartIds.Add(part.Id);
		order.Cost += part.Price * qty * PricingPolicy.UsedPartMarkup;
		order.StatusHistory.Add($"{DateTime.Now:g}: part used {part.Name} x{qty}");
		return true;
	}

	public string BuildDetails(RepairOrder order)
	{
		var sb = new StringBuilder();
		sb.AppendLine(order.ToString());
		sb.AppendLine(order.ProblemDescription);
		sb.AppendLine("Works:");
		foreach (var work in order.Works)
			sb.AppendLine(" - " + work);
		sb.AppendLine("History:");
		foreach (var h in order.StatusHistory)
			sb.AppendLine(" - " + h);
        if (order.Customer?.Cars.Count > 0)
            sb.AppendLine("First car owner phone: " + order.Customer.FirstCarOwnerPhone());
        return sb.ToString();
	}

	public List<RepairOrder> GetForMechanic(Mechanic m, List<RepairOrder> orders)
	{
		var result = new List<RepairOrder>();
		foreach (var id in m.AssignedOrderIds)
		{
			var o = orders.FirstOrDefault(x => x.Id == id);
			if (o != null)
				result.Add(o);
		}
		return result;
	}
}