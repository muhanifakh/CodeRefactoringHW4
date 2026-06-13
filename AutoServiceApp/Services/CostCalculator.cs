using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class CostCalculator
{
	public decimal CalculateOrderCost(RepairOrder order, List<Part> parts, bool final, string paymentMethod)
	{
		var works = order.Works.Sum(x => x.Cost + (decimal)x.Hours * (order.AssignedMechanic?.HourRate ?? 0));
		var partsCost = order.UsedPartIds
			.Select(id => parts.FirstOrDefault(p => p.Id == id))
			.Where(p => p != null)
			.Sum(p => p!.Price * 1.20m);

		var result = works + partsCost;
		if (paymentMethod == "card")
			result += result * 0.05m;
		if (order.Customer != null && order.Customer.Cars.Count > 2)
			result -= result * 0.10m;
		if (final && order.Status == "Ready")
			result += 500;

		var discount = result > 10000 ? result * 0.15m : 0;
		return result - discount;
	}
}