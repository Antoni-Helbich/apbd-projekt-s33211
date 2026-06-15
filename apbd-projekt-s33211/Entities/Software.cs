namespace apbd_projekt_s33211.Entities;

public class Software
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string CurrentVersion { get; set; }
    public string Category { get; set; }
    public decimal BasePricePerYear { get; set; }

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}