using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace apbd_projekt_s33211.DTOs.CustomersDTOs;

[JsonDerivedType(typeof(IndividualCustomerPostDto))]
[JsonDerivedType(typeof(CompanyCustomerPostDto))]
public abstract class CustomerPostDto
{
    [Required(ErrorMessage = "Email jest wymagany.")]
    [EmailAddress(ErrorMessage = "Niepoprawny format adresu email.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Numer telefonu jest wymagany.")]
    [Phone(ErrorMessage = "Niepoprawny format numeru telefonu.")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "Adres jest wymagany.")]
    [MaxLength(200)]
    public string Address { get; set; }
}

public class IndividualCustomerPostDto : CustomerPostDto
{
    [Required(ErrorMessage = "Imię jest wymagane.")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Nazwisko jest wymagane.")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "PESEL jest wymagany.")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "PESEL musi mieć dokładnie 11 znaków.")]
    public string Pesel { get; set; }
}

public class CompanyCustomerPostDto : CustomerPostDto
{
    [Required(ErrorMessage = "Nazwa firmy jest wymagana.")]
    public string CompanyName { get; set; }

    [Required(ErrorMessage = "KRS jest wymagany.")]
    [StringLength(10, MinimumLength = 10, ErrorMessage = "KRS musi mieć dokładnie 10 znaków.")]
    public string Krs { get; set; }
}