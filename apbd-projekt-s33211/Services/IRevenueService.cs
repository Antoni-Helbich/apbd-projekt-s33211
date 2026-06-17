namespace apbd_projekt_s33211.Services;

public interface IRevenueService
{
    public Task<decimal> GetRevenueAsync(int? id, string? currency);
    public Task<decimal> GetExpectedRevenueAsync(int? id, string? currency);
}