using apbd_projekt_s33211.Data;
using apbd_projekt_s33211.Entities;
using apbd_projekt_s33211.Services;
using Microsoft.EntityFrameworkCore;

namespace apbd_projekt_tests_s33211;

public class RevenueServiceTests
    {
        private async Task<AppDbContext> GetInMemoryDbContextAsync()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) 
                .Options;

            var dbContext = new AppDbContext(options);

            dbContext.Contracts.AddRange(
                new Contract { Id = 1, SoftwareId = 1, TotalPrice = 10000m, Status = Enums.ContractStatus.Payed }, 
                new Contract { Id = 2, SoftwareId = 1, TotalPrice = 5000m, Status = Enums.ContractStatus.Pending }, 
                new Contract { Id = 3, SoftwareId = 1, TotalPrice = 3000m, Status = Enums.ContractStatus.Cancelled } 
            );
            
            await dbContext.SaveChangesAsync();
            return dbContext;
        }

        [Fact]
        public async Task GetRevenueAsync_ReturnsOnlySignedContracts()
        {
            var dbContext = await GetInMemoryDbContextAsync();
            var service = new RevenueService(dbContext);
            
            var currentRevenue = await service.GetRevenueAsync(id: null, currency: null);
            
            Assert.Equal(10000m, currentRevenue); 
        }

        [Fact]
        public async Task GetExpectedRevenueAsync_ReturnsSignedAndDraftContracts()
        {
            var dbContext = await GetInMemoryDbContextAsync();
            var service = new RevenueService(dbContext);
            
            var expectedRevenue = await service.GetExpectedRevenueAsync(id: null, currency: null);

            Assert.Equal(15000m, expectedRevenue);
        }
    }