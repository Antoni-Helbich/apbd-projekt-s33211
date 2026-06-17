namespace apbd_projekt_s33211.DTOs.ContractDTOs;

public class ContractResponseDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int SoftwareId { get; set; }
    public string Version { get; set; }
        
    public decimal TotalPrice { get; set; }
    public decimal? MaxDiscountPercent { get; set; }
    public bool IsLoyaltyApplied { get; set; }
        
    public string Status { get; set; }
    public DateTime PaymentStartDate { get; set; }
    public DateTime PaymentEndDate { get; set; }
    public DateTime UpdatesAvailableUntil { get; set; }
}