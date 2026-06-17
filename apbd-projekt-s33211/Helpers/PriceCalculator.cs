namespace apbd_projekt_s33211.Helpers;

public class PriceCalculator
{
    public static decimal CalculateFinalPrice(
        decimal basePrice, 
        int additionalSupportYears, 
        decimal maxDiscountPercent, 
        bool isLoyalCustomer)
    {
        decimal additionalSupportCost = additionalSupportYears * 1000m;
        
        decimal totalDiscountPercent = maxDiscountPercent;
        if (isLoyalCustomer)
        {
            totalDiscountPercent += 5m; 
        }
        
        if (totalDiscountPercent > 100m)
        {
            totalDiscountPercent = 100m;
        }
        
        decimal discountValue = basePrice * (totalDiscountPercent / 100m);
            
        decimal finalPrice = (basePrice - discountValue) + additionalSupportCost;

        return finalPrice;
    }
}