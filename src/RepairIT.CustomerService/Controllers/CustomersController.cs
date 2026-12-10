using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Customers;

namespace RepairIT.CustomerService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(
    ICustomerService customerService,
    ILogger<CustomersController> logger
) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Customer>>> GetAll()
    {
        logger.LogInformation("Getting all customers");
        var result = await customerService.GetAllAsync();

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Customer>> GetById(Guid id)
    {
        logger.LogInformation("Getting customer with ID {Id}", id);
        var result = await customerService.GetByIdAsync(id);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        if (result.Error == CustomerErrors.CouldNotFindCustomerById)
        {
            return NotFound();
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> Add([FromBody] Customer customer)
    {
        logger.LogInformation("Adding a new customer with ID {Id}", customer.Id);
        var result = await customerService.AddAsync(customer);

        if (result.IsSuccess)
        {
            var customerCreated = result.Value;
            return CreatedAtAction(
                nameof(GetById),
                new { id = customerCreated.Id },
                customerCreated
            );
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Customer>> Update(Guid id, [FromBody] Customer customer)
    {
        if (id != customer.Id)
        {
            return BadRequest();
        }

        logger.LogInformation("Updating customer with ID {Id}", id);
        var result = await customerService.UpdateAsync(id, customer);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        if (result.Error == CustomerErrors.CouldNotFindCustomerById)
        {
            return NotFound();
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export()
    {
        logger.LogInformation("Exporting customers");
        var result = await customerService.ExportToCsvAsync();

        if (result.IsSuccess)
        {
            byte[] content =
            [
                .. Encoding.UTF8.GetPreamble(),
                .. Encoding.UTF8.GetBytes(result.Value),
            ];
            return File(content, "text/csv", "customers.csv");
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }
}
