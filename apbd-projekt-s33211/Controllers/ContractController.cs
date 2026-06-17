using apbd_projekt_s33211.DTOs.ContractDTOs;
using apbd_projekt_s33211.Exceptions;
using apbd_projekt_s33211.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace apbd_projekt_s33211.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractController : ControllerBase
    {
        readonly IContractService _contractService;

        public ContractController(IContractService contractService)
        {
            _contractService = contractService;
        }
        
        [HttpPost]
        [Authorize]
        [Route("contract")]
        public async Task<IActionResult> CreateContractAsync([FromBody] ContractPostDto dto)
        {
            try
            {
                var res = await _contractService.PostContractAsync(dto);
                return Ok(res);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (ConflictException e)
            {
                return Conflict(e.Message);
            }
        }

        [HttpPost]
        [Authorize]
        [Route("payment")]
        public async Task<IActionResult> CreatePaymentAsync([FromBody] PaymentPostDto dto)
        {
            try
            {
                var res = await _contractService.PostPaymentAsync(dto);
                return Ok(res);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (ConflictException e)
            {
                return Conflict(e.Message);
            }
        }
    }
}
