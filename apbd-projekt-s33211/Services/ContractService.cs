using apbd_projekt_s33211.Data;
using apbd_projekt_s33211.DTOs.ContractDTOs;
using apbd_projekt_s33211.Entities;
using apbd_projekt_s33211.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace apbd_projekt_s33211.Services;

public class ContractService : IContractService
{
    private readonly AppDbContext _dbContext;
    public ContractService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<int> PostContractAsync(ContractPostDto dto)
    {
        var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == dto.CustomerId);
        if (customer == null)
        {
            throw new NotFoundException("Nie znaleziono klienta o podanym id.");
        }
        if (customer is IndividualCustomer { IsDeleted: true })
        {
            throw new ConflictException("Klient jest usunięty.");
        }

        var software = await _dbContext.Softwares.FirstOrDefaultAsync(s => s.Id == dto.SoftwareId);
        if (software == null)
        {
            throw new NotFoundException("Nie znaleziono oprogramowania o podanym id.");
        }

        return 0;
    }
}