namespace apbd_projekt_s33211.Entities;

public class ContractPayment
{
    public int Id { get; set; }
    public int ContractId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DatePaid { get; set; }
    public bool IsRefunded { get; set; }

    public Contract Contract { get; set; } = null!;
}