using apbd_projekt_s33211.DTOs.CustomersDTOs;

namespace apbd_projekt_s33211.Services;

public interface ICustomerService
{
    public Task<List<CustomerGetDto>> GetAllCustomersAsync();
    public Task<IndividualCustomerGetDto> PostIndividualCustomerAsync(IndividualCustomerPostDto individualDto);
    public Task<CompanyCustomerGetDto> PostCompanyCustomerAsync(CompanyCustomerPostDto individualDto);
    public Task PutIndividualCustomerAsync(IndividualCustomerPutDto individualDto, int id);
    public Task PutCompanyCustomerAsync(CompanyCustomerPutDto individualDto, int id);
    public Task DeleteIndividualCustomerAsync(int id);
    
}