namespace AutoServiceApp.Services;


public static class PricingPolicy
{
	// Markups
	public const decimal PartsCostMarkup = 1.20m;  
	public const decimal UsedPartMarkup = 1.50m; 

	// Surcharges / discounts
	public const decimal CardSurchargeRate = 0.05m;
	public const decimal LoyaltyDiscountRate = 0.10m;
	public const int LoyaltyCarThreshold = 2; 

	// Final invoice adjustments
	public const decimal FinalReadyFee = 500m;
	public const decimal LargeOrderThreshold = 10000m; 
	public const decimal LargeOrderDiscountRate = 0.15m;
}