using apbd_projekt_s33211.Data;
using apbd_projekt_s33211.DTOs.ContractDTOs;
using apbd_projekt_s33211.Entities;
using apbd_projekt_s33211.Exceptions;
using apbd_projekt_s33211.Helpers;
using Microsoft.EntityFrameworkCore;

namespace apbd_projekt_s33211.Services;

public class ContractService : IContractService
{
    private readonly AppDbContext _dbContext;
    public ContractService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<ContractResponseDto> PostContractAsync(ContractPostDto dto)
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

        var existingContract = await _dbContext.Contracts.FirstOrDefaultAsync(c =>
            c.CustomerId == dto.CustomerId && c.SoftwareId == dto.SoftwareId &&
            c.Status != Enums.ContractStatus.Cancelled);
        if (existingContract != null)
        {
            throw new ConflictException("Istnieje już kontrakt na to oprogramowanie dla tego klienta.");
        }

        var price = software.BasePrice;
        bool isLoyal = await _dbContext.Contracts.AnyAsync(c => c.CustomerId == customer.Id && c.Status == Enums.ContractStatus.Payed);
        var maxDiscount = await _dbContext.Discounts
            .Where(d => d.SoftwareId == software.Id || d.SoftwareId == null)
            .Where(d => d.StartDate <= DateTime.Now && d.EndDate >= DateTime.Now)
            .OrderByDescending(d => d.Percentage)
            .Select(d => d.Percentage)
            .FirstOrDefaultAsync();
        
        decimal finalPrice = PriceCalculator.CalculateFinalPrice(
            basePrice: price, 
            additionalSupportYears: dto.SupportYears, 
            maxDiscountPercent: maxDiscount, 
            isLoyalCustomer: isLoyal
        );

        var newContract = new Contract
        {
            CustomerId = dto.CustomerId,
            SoftwareId = dto.SoftwareId,
            Version = software.CurrentVersion,
            PaymentStartDate = dto.PaymentStartDate,
            PaymentEndDate = dto.PaymentStartDate.AddDays(dto.PaymentDays),
            SupportYears = dto.SupportYears,
            TotalPrice = finalPrice,
            Status = Enums.ContractStatus.Pending,
            MaxDiscountPercent = maxDiscount,
            IsLoyaltyApplied = isLoyal,
            CreatedAt = DateTime.Now,
            UpdatesAvailableUntil = dto.PaymentStartDate.AddYears(1 + dto.SupportYears)
        };

        _dbContext.Contracts.Add(newContract);
        await _dbContext.SaveChangesAsync();
        
        return new ContractResponseDto
        {
            Id = newContract.Id,
            CustomerId = newContract.CustomerId,
            SoftwareId = newContract.SoftwareId,
            Version = newContract.Version,
            PaymentStartDate = newContract.PaymentStartDate,
            PaymentEndDate = newContract.PaymentEndDate,
            TotalPrice = newContract.TotalPrice,
            IsLoyaltyApplied = newContract.IsLoyaltyApplied,
            Status = newContract.Status.ToString(),
            UpdatesAvailableUntil = newContract.UpdatesAvailableUntil,
            MaxDiscountPercent = newContract.MaxDiscountPercent
        };
    }

    public async Task<PaymentResponseDto> PostPaymentAsync(PaymentPostDto dto)
    {
        var contract = await _dbContext.Contracts.Where(c => c.Id == dto.ContractId)
            .Include(contract => contract.Payments).FirstOrDefaultAsync();
        if (contract == null)
        {
            throw new NotFoundException("Nie znaleziono kontraktu o podanym id.");
        }

        if (contract.Status == Enums.ContractStatus.Cancelled)
        {
            throw new ConflictException("Kontrakt został już anulowany.");
        }
        if (contract.Status == Enums.ContractStatus.Payed)
        {
            throw new ConflictException("Kontrakt został już opłacony.");
        }

        if (DateTime.Now > contract.PaymentEndDate)
        {
            contract.Status = Enums.ContractStatus.Cancelled;
            foreach (var payment in contract.Payments)
            {
                payment.IsRefunded = true;
            }

            await _dbContext.SaveChangesAsync();
            throw new ConflictException(
                "Termin płatności minął. Kontrakt został anulowany, a dotychczasowe wpłaty zwrócone.");
        }
        if (DateTime.Now < contract.PaymentStartDate)
        {
            throw new ConflictException("Okres płatności jeszcze się nie rozpoczął.");
        }
            

        decimal alreadyPaid = contract.Payments.Sum(p => p.Amount);
        decimal remainingAmount =  contract.TotalPrice - alreadyPaid;
        if (dto.Amount > remainingAmount)
        {
            throw new ConflictException("Wpłata wyższa niż pozostała należność. Do zapłaty pozostało: " +
                                        remainingAmount);
        }

        var newPayment = new ContractPayment
        {
            ContractId = dto.ContractId,
            Amount = dto.Amount,
            DatePaid = DateTime.Now,
            IsRefunded = false,
        };
        _dbContext.ContractPayments.Add(newPayment);

        if (dto.Amount + alreadyPaid == contract.TotalPrice)
        {
            contract.Status = Enums.ContractStatus.Payed;
        }
        await _dbContext.SaveChangesAsync();

        return new PaymentResponseDto
        {
            Id = newPayment.Id,
            ContractId = newPayment.ContractId,
            Amount = newPayment.Amount,
            DatePaid = newPayment.DatePaid,
        };
    }
}