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
			.Sum(p => p!.Price * PricingPolicy.PartsCostMarkup);

		var result = works + partsCost;
		if (paymentMethod == "card")
			result += result * PricingPolicy.CardSurchargeRate;
		if (order.Customer != null && order.Customer.Cars.Count > PricingPolicy.LoyaltyCarThreshold)
			result -= result * PricingPolicy.LoyaltyDiscountRate;
		if (final && order.Status == "Ready")
			result += PricingPolicy.FinalReadyFee;

		var discount = result > PricingPolicy.LargeOrderThreshold
			? result * PricingPolicy.LargeOrderDiscountRate
			: 0;
		return result - discount;
	}
}