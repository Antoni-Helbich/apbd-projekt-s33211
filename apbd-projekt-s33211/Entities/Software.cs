namespace apbd_projekt_s33211.Entities;

public class Software
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CurrentVersion { get; set; }  = string.Empty;
    public Enums.SoftwareCategory Category { get; set; }
    public decimal BasePricePerYear { get; set; }

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    public ICollection<Discount> Discounts { get; set; } = new List<Discount>();
}