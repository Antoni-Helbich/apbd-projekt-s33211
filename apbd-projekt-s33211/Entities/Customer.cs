namespace apbd_projekt_s33211.Entities;

public abstract class Customer
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty; 

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}