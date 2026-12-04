using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Repairs;

namespace RepairIT.RepairService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepairsController(IRepairService repairService, ILogger<RepairsController> logger)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Repair>>> GetAll()
    {
        logger.LogInformation("Getting all repairs");
        var result = await repairService.GetAllAsync();

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Repair>> GetById(Guid id)
    {
        logger.LogInformation("Getting repair with ID {Id}", id);
        var result = await repairService.GetByIdAsync(id);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        if (result.Error == RepairErrors.CouldNotFindRepairById)
        {
            return NotFound();
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpPost]
    public async Task<ActionResult<Repair>> Add([FromBody] Repair repair)
    {
        logger.LogInformation("Registering a new repair with ID {Id}", repair.Id);
        var result = await repairService.AddAsync(repair);

        if (result.IsSuccess)
        {
            var repairCreated = result.Value;
            return CreatedAtAction(nameof(GetById), new { id = repairCreated.Id }, repairCreated);
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpPost("{id:guid}/close")]
    public async Task<ActionResult<Repair>> Close(Guid id)
    {
        logger.LogInformation("Closing repair with ID {Id}", id);
        var result = await repairService.CloseAsync(id);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        if (result.Error == RepairErrors.CouldNotFindRepairById)
        {
            return NotFound();
        }

        if (result.Error == RepairErrors.RepairAlreadyClosed)
        {
            return Conflict(result.Error.Message);
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }
}
