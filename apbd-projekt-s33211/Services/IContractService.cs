using apbd_projekt_s33211.DTOs.ContractDTOs;

namespace apbd_projekt_s33211.Services;

public interface IContractService
{
    public Task<int> PostContractAsync(ContractPostDto dto);
}