using apbd_projekt_s33211.Helpers;

namespace apbd_projekt_tests_s33211;

public class PriceCalculatorTests
{
    [Fact]
    public void NoDiscounts()
    {
        decimal basePrice = 12000m;
        int supportYears = 0;
        decimal discountPercent = 0m;
        bool isLoyal = false;
        
        var result = PriceCalculator.CalculateFinalPrice(basePrice, supportYears, discountPercent, isLoyal);
        Assert.Equal(basePrice, result);
    }
    
    [Fact]
    public void CalculateFinalPrice_TwoYearsSupport_Adds2000ToPrice()
    {
        decimal basePrice = 10000m;
        int supportYears = 2; 
        decimal discountPercent = 0m;
        bool isLoyal = false;
        
        var result = PriceCalculator.CalculateFinalPrice(basePrice, supportYears, discountPercent, isLoyal);
        Assert.Equal(12000m, result); 
    }
    
    [Theory] 
    [InlineData(10000, 10, true, 8500)]  
    [InlineData(10000, 50, false, 5000)]
    public void CalculateFinalPrice_WithDiscounts_CalculatesCorrectly(decimal basePrice, decimal discount, bool loyal, decimal expectedOutput)
    {
        var result = PriceCalculator.CalculateFinalPrice(basePrice, 0, discount, loyal);
        Assert.Equal(expectedOutput, result);
    }
}