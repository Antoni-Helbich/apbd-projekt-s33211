using apbd_projekt_s33211.DTOs.CustomersDTOs;
using apbd_projekt_s33211.Entities;
using apbd_projekt_s33211.Exceptions;
using apbd_projekt_s33211.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace apbd_projekt_s33211.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllCustomers()
        {
            var res = await _customerService.GetAllCustomersAsync();
            return Ok(res);
        }

        [HttpPost]
        [Route("individual")]
        [Authorize]
        public async Task<IActionResult> CreateIndividualCustomerAsync([FromBody] IndividualCustomerPostDto individualDto)
        {
            var res = await _customerService.PostIndividualCustomerAsync(individualDto);
            return Ok(res);
        }

        [HttpPost]
        [Route("company")]
        [Authorize]
        public async Task<IActionResult> CreateCompanyCustomerAsync([FromBody] CompanyCustomerPostDto individualDto)
        {
            var res = await _customerService.PostCompanyCustomerAsync(individualDto);
            return Ok(res);
        }

        [HttpPut]
        [Route("individual/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateIndividualCustomerAsync([FromBody] IndividualCustomerPutDto individualDto, int id)
        {
            try
            {
                await _customerService.PutIndividualCustomerAsync(individualDto, id);
                return Ok();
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

        [HttpPut]
        [Route("company/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCompanyCustomerAsync([FromBody] CompanyCustomerPutDto companyDto, int id)
        {
            try
            {
                await _customerService.PutCompanyCustomerAsync(companyDto, id);
                return Ok();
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

        [HttpDelete]
        [Route("individual/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteIndividualCustomerAsync(int id)
        {
            try
            {
                await _customerService.DeleteIndividualCustomerAsync(id);
                return NoContent();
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
