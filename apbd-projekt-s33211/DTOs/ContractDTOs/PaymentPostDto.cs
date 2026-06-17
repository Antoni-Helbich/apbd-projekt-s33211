using System.ComponentModel.DataAnnotations;

namespace apbd_projekt_s33211.DTOs.ContractDTOs;

public class PaymentPostDto
{
    [Required]
    public int ContractId { get; set; }
    [Required]
    public decimal Amount { get; set; }
}