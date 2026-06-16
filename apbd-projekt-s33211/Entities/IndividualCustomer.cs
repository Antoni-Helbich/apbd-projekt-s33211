namespace apbd_projekt_s33211.Entities;

public class IndividualCustomer : Customer
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PESEL { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } 
}