using System.ComponentModel.DataAnnotations;

namespace apbd_projekt_s33211.DTOs.ContractDTOs;


public class ContractPostDto
{
    [Required]
    public int CustomerId { get; set; }
    
    [Required]
    public int SoftwareId { get; set; }
    
    [Required]
    public DateTime PaymentStartDate { get; set; }
    
    [Required] 
    [Range(3, 30, ErrorMessage = "Płatność za kontrakt może trwać od 3 do 30 dni.")]
    public int PaymentDays { get; set; }
    
    [Required]
    [Range(0, 3, ErrorMessage = "Dodatkowe wsparcie może wynosić tylko 0, 1, 2 lub 3 lata.")]
    public int SupportYears { get; set; }
}
    