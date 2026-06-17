using apbd_projekt_s33211.Exceptions;
using apbd_projekt_s33211.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace apbd_projekt_s33211.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RevenueController : ControllerBase
    {
        private readonly IRevenueService _revenueService;

        public RevenueController(IRevenueService revenueService)
        {
            _revenueService = revenueService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetRevenueAsync([FromQuery] int? id,[FromQuery] string? currency)
        {
            try
            {
                var res = await _revenueService.GetRevenueAsync(id, currency);
                return Ok(res);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (BadHttpRequestException e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Authorize]
        [Route("expected")]
        public async Task<IActionResult> GetExpectedRevenueAsync([FromQuery] int? id, [FromQuery] string? currency)
        {
            try
            {
                var res = await _revenueService.GetExpectedRevenueAsync(id, currency);
                return Ok(res);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (BadHttpRequestException e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
