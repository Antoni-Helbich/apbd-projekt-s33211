using System.Text.Json.Serialization;

namespace apbd_projekt_s33211.DTOs.CustomersDTOs;

[JsonDerivedType(typeof(IndividualCustomerGetDto))]
[JsonDerivedType(typeof(CompanyCustomerGetDto))]
public abstract class CustomerGetDto
{
    public int Id { get; set; }
    public string Type { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
}

public class IndividualCustomerGetDto : CustomerGetDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Pesel { get; set; }
    public bool IsDeleted { get; set; }
}

public class CompanyCustomerGetDto : CustomerGetDto
{
    public string CompanyName { get; set; }
    public string Krs { get; set; }
}