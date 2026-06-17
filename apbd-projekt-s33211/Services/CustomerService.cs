using apbd_projekt_s33211.Data;
using apbd_projekt_s33211.DTOs.CustomersDTOs;
using apbd_projekt_s33211.Entities;
using apbd_projekt_s33211.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace apbd_projekt_s33211.Services;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _dbContext;

    public CustomerService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    
    public async Task<List<CustomerGetDto>> GetAllCustomersAsync()
    {
        var customers = await _dbContext.Customers.ToListAsync();
        
        var res = customers.Select<Customer, CustomerGetDto>(c =>
        {
            if (c is IndividualCustomer individual)
            {
                return new IndividualCustomerGetDto
                {
                    Id = individual.Id,
                    Type = "Individual",
                    Email = individual.Email,
                    Phone = individual.Phone,
                    Address = individual.Address,
                    FirstName = individual.FirstName,
                    LastName = individual.LastName,
                    Pesel = individual.PESEL,
                    IsDeleted = individual.IsDeleted
                };
            }
            else if (c is CompanyCustomer company)
            {
                return new CompanyCustomerGetDto
                {
                    Id = company.Id,
                    Type = "Company",
                    Email = company.Email,
                    Phone = company.Phone,
                    Address = company.Address,
                    CompanyName = company.CompanyName,
                    Krs = company.KRS
                };
            }
            
            throw new InvalidOperationException("Znaleziono w bazie klienta o nieznanym typie.");
        
        }).ToList(); 

        return res;
    }

    public async Task<IndividualCustomerGetDto> PostIndividualCustomerAsync(IndividualCustomerPostDto individual)
    {
        var individualCustomer = new IndividualCustomer
        {
            Email = individual.Email,
            Phone = individual.Phone,
            Address = individual.Address,
            FirstName = individual.FirstName,
            LastName = individual.LastName,
            PESEL = individual.Pesel,
            IsDeleted = false
        };

        _dbContext.IndividualCustomers.Add(individualCustomer);
        await _dbContext.SaveChangesAsync();
    
        return new IndividualCustomerGetDto
        {
            Id = individualCustomer.Id,
            Type = "Individual",
            Email = individualCustomer.Email,
            Phone = individualCustomer.Phone,
            Address = individualCustomer.Address,
            FirstName = individualCustomer.FirstName,
            LastName = individualCustomer.LastName,
            Pesel = individualCustomer.PESEL,
            IsDeleted = individualCustomer.IsDeleted
        };
    }

    public async Task<CompanyCustomerGetDto> PostCompanyCustomerAsync(CompanyCustomerPostDto company)
    {
        var companyCustomer = new CompanyCustomer
        {
            Email = company.Email,
            Phone = company.Phone,
            Address = company.Address,
            CompanyName = company.CompanyName,
            KRS = company.Krs
        };

        _dbContext.CompanyCustomers.Add(companyCustomer);
        await _dbContext.SaveChangesAsync();
    
        return new CompanyCustomerGetDto
        {
            Id = companyCustomer.Id,
            Type = "Company",
            Email = companyCustomer.Email,
            Phone = companyCustomer.Phone,
            Address = companyCustomer.Address,
            CompanyName = companyCustomer.CompanyName,
            Krs = companyCustomer.KRS
        };
    }

    public async Task PutIndividualCustomerAsync(IndividualCustomerPutDto individualDto, int id)
    {
        var individual = await _dbContext.IndividualCustomers.FirstOrDefaultAsync(c => c.Id == id);
    
        if (individual == null)
        {
            throw new NotFoundException("Nie znaleziono klienta indywidualnego o podanym Id.");
        }
        
        if (individual.IsDeleted)
        {
            throw new NotFoundException("Klient o podanym Id został usunięty i nie może być edytowany.");
        }

        individual.Address = individualDto.Address;
        individual.Phone = individualDto.Phone;
        individual.Email = individualDto.Email;
        individual.FirstName = individualDto.FirstName;
        individual.LastName = individualDto.LastName;
    
        await _dbContext.SaveChangesAsync();
    }

    public async Task PutCompanyCustomerAsync(CompanyCustomerPutDto companyDto, int id)
    {
        var company = await _dbContext.CompanyCustomers.FirstOrDefaultAsync(c => c.Id == id);
    
        if (company == null)
        {
            throw new NotFoundException("Nie znaleziono firmy o podanym Id.");
        }
        

        company.Address = companyDto.Address;
        company.Phone = companyDto.Phone;
        company.Email = companyDto.Email;
        company.CompanyName = companyDto.CompanyName;
    
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteIndividualCustomerAsync(int id)
    {
        var individual = await _dbContext.IndividualCustomers.FirstOrDefaultAsync(c => c.Id == id);
        if (individual == null)
        {
            throw new NotFoundException("Nie znaleziono klienta o podanym id.");
        }
        if (individual.IsDeleted)
        {
            throw new ConflictException("Klient jest już usunięty.");
        }
        individual.IsDeleted = true;
        individual.Email = $"deleted_{id}@domain.com";
        individual.Phone = $"deleted_{id}";
        individual.FirstName = "Deleted";
        individual.LastName = "Deleted";
        individual.Address = "Deleted";
        individual.PESEL = $"Deleted_{id}";
        await _dbContext.SaveChangesAsync();
    }
    
    
}