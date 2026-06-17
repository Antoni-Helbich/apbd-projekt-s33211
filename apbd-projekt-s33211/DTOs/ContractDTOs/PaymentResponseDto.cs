namespace apbd_projekt_s33211.DTOs.ContractDTOs;

public class PaymentResponseDto
{
    public int Id { get; set; }
    public int ContractId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DatePaid { get; set; }
}