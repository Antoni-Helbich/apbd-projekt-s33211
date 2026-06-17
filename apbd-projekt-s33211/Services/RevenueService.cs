using apbd_projekt_s33211.Data;
using apbd_projekt_s33211.Entities;
using apbd_projekt_s33211.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace apbd_projekt_s33211.Services;

public class RevenueService : IRevenueService
{
    private readonly AppDbContext _dbContext;

    public RevenueService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    private static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri("https://api.nbp.pl/api/exchangerates/rates/"),
    };
    
    public async Task<decimal> GetRevenueAsync(int? id, string? currency)
    {
        var revenue = await _dbContext.Contracts.Where(c => c.Status == Enums.ContractStatus.Payed && (id == null || c.SoftwareId == id))
            .SumAsync(c => c.TotalPrice);

        if (string.IsNullOrWhiteSpace(currency) || currency.ToUpper() == "PLN")
        {
            return revenue;
        }

        var exchangeRate = await ExchangeRatePlnAsync(currency);
        if (exchangeRate == -1m)
        {
            throw new NotFoundException($"The exchange rate for {currency} was not found.");
        }
        return Math.Round(revenue/exchangeRate, 2);
    }

    public async Task<decimal> GetExpectedRevenueAsync(int? id, string? currency)
    {
        var revenue = await _dbContext.Contracts.Where(c => (c.Status == Enums.ContractStatus.Payed || c.Status == Enums.ContractStatus.Pending) && (id == null || c.SoftwareId == id))
            .SumAsync(c => c.TotalPrice);
        
        if (string.IsNullOrWhiteSpace(currency) || currency.ToUpper() == "PLN")
        {
            return revenue;
        }

        var exchangeRate = await ExchangeRatePlnAsync(currency);
        if (exchangeRate == -1m)
        {
            throw new NotFoundException($"The exchange rate for {currency} was not found.");
        }
        return Math.Round(revenue/exchangeRate, 2);
    }

    public static async Task<decimal> ExchangeRatePlnAsync(string currency)
    {
        currency = currency.ToUpper();

        try
        {
            var responseA = await Client.GetFromJsonAsync<NbpResponse>($"A/{currency}/?format=json");
            if (responseA != null && responseA.Rates.Any())
            {
                return responseA.Rates.First().Mid;
            }
        }
        catch (Exception)
        {
            try
            {
                var responseB = await Client.GetFromJsonAsync<NbpResponse>($"B/{currency}/?format=json");
                if (responseB != null && responseB.Rates.Any())
                {
                    return responseB.Rates.First().Mid;
                }
            }
            catch (Exception)
            {
                return -1m;
            }
            
        }

        throw new BadHttpRequestException("Błąd podczas komunikacji z NBP.");
    }

    public class NbpResponse
    {
        public List<NbpRate> Rates { get; set; }
    }

    public class NbpRate
    {
        public decimal Mid { get; set; }
    }

}