namespace apbd_projekt_s33211.Entities;

public class Discount
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    public int? SoftwareId {get; set;}
    public Software? Software { get; set; }
}