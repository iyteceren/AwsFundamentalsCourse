using CustomersWebAPI.DTOs;
using CustomersWebAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomersWebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public sealed class CustomersController(CustomerRepository customerRepository) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerDto request)
        {
            bool result = await customerRepository.CreateAsync(request);
            return NoContent();
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateCustomerDto request)
        {
            DateTime requestStarted= DateTime.Now;
            bool result = await customerRepository.UpdateAsync(request,requestStarted);
            return NoContent();
        }
        [HttpGet]
        public async Task<IActionResult> DeleteById(Guid id)
        {
            bool result = await customerRepository.DeleteByIdAsync(id);
            return NoContent();
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
           IEnumerable<CustomerDto> customers=await customerRepository.GetAllAsync();
            return Ok(customers);
        }
    }
}
