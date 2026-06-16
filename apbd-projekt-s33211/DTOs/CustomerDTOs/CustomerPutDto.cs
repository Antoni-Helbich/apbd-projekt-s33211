using System.ComponentModel.DataAnnotations;

namespace apbd_projekt_s33211.DTOs.CustomersDTOs;

public abstract class CustomerPutDto
{
    [Required(ErrorMessage = "Email jest wymagany.")]
    [EmailAddress(ErrorMessage = "Niepoprawny format adresu email.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Numer telefonu jest wymagany.")]
    [Phone(ErrorMessage = "Niepoprawny format numeru telefonu.")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "Adres jest wymagany.")]
    public string Address { get; set; }
}

public class IndividualCustomerPutDto : CustomerPutDto
{
    [Required(ErrorMessage = "Imię jest wymagane.")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Nazwisko jest wymagane.")]
    public string LastName { get; set; }
}

public class CompanyCustomerPutDto : CustomerPutDto
{
    [Required(ErrorMessage = "Nazwa firmy jest wymagana.")]
    public string CompanyName { get; set; }
}