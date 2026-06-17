using apbd_projekt_s33211.DTOs.ContractDTOs;

namespace apbd_projekt_s33211.Services;

public interface IContractService
{
    public Task<ContractResponseDto> PostContractAsync(ContractPostDto dto);
    public Task<PaymentResponseDto> PostPaymentAsync(PaymentPostDto dto);
}