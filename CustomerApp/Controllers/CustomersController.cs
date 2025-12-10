using Microsoft.AspNetCore.Mvc;
using CustomerApp.Common;
using CustomerApp.Application.Services;
using CustomerApp.Application.DTO;

namespace CustomerApp.Controllers;

[Route("api/[controller]")]
public class CustomersController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }
    [HttpGet]
    public async Task<IActionResult> GetCustomers()
    {
        Response<IEnumerable<CustomerDTO>> response = await _customerService.GetAllCustomers();
        if (response.IsSuccess)
        {
            return Ok(response);
        }
        return BadRequest(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(Guid id)
    {
        Response<CustomerDTO> response = await _customerService.GetCustomerById(id);
        if (response.IsSuccess)
        {
            return Ok(response);
        }
        return NotFound(response);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerRequest customerRequest)
    {
        Response<CustomerDTO> response = await _customerService.AddCustomer(customerRequest);
        if (response.IsSuccess)
        {
            return CreatedAtAction(nameof(GetCustomerById), new { id = response.Data?.Id }, response);
        }
        return BadRequest(response);

    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(Guid id, [FromBody] UpdateRequest updateRequest)
    {
        if (id != updateRequest.Id)
        {
            return BadRequest(Response<CustomerDTO>.Fail("ID mismatch"));
        }
        Response<CustomerDTO> response = await _customerService.UpdateCustomer(updateRequest);
        if (response.IsSuccess)
        {
            return Ok(response);
        }
        return BadRequest(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(Guid id)
    {
        Response<CustomerDTO> response = await _customerService.DeleteCustomer(id);
        if (response.IsSuccess)
        {
            return Ok(response);
        }
        return NotFound(response);
    }
}
