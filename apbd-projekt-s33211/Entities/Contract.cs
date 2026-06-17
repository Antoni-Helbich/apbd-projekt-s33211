namespace apbd_projekt_s33211.Entities;

public class Contract
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int SoftwareId { get; set; }
    public string Version { get; set; } = string.Empty;
    public DateTime PaymentStartDate { get; set; }
    public DateTime PaymentEndDate { get; set; }
    public int SupportYears { get; set; }
    public decimal TotalPrice { get; set; }
    public Enums.ContractStatus Status { get; set; } = Enums.ContractStatus.Pending;
    public decimal? MaxDiscountPercent { get; set; }
    public bool IsLoyaltyApplied { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatesAvailableUntil { get; set; }

    public virtual Customer Customer { get; set; } = null!;
    public virtual Software Software { get; set; } = null!;
    public virtual ICollection<ContractPayment> Payments { get; set; } = new List<ContractPayment>();
}