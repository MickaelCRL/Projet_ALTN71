using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Sales;

namespace RepairIT.SalesService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController(ISaleService saleService, ILogger<SalesController> logger)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Sale>>> GetAll()
    {
        logger.LogInformation("Getting sales history");
        var result = await saleService.GetAllAsync();

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Sale>> GetById(Guid id)
    {
        logger.LogInformation("Getting sale with ID {Id}", id);
        var result = await saleService.GetByIdAsync(id);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        if (result.Error == SaleErrors.CouldNotFindSaleById)
        {
            return NotFound();
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpPost]
    public async Task<ActionResult<Sale>> Add([FromBody] Sale sale)
    {
        logger.LogInformation("Registering a new sale with ID {Id}", sale.Id);
        var result = await saleService.AddAsync(sale);

        if (result.IsSuccess)
        {
            var saleCreated = result.Value;
            return CreatedAtAction(nameof(GetById), new { id = saleCreated.Id }, saleCreated);
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<SalesStatistics>> GetStatistics()
    {
        logger.LogInformation("Getting sales statistics");
        var result = await saleService.GetStatisticsAsync();

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpGet("revenue")]
    public async Task<ActionResult<IEnumerable<MonthlyRevenue>>> GetMonthlyRevenues()
    {
        logger.LogInformation("Getting monthly revenues");
        var result = await saleService.GetMonthlyRevenuesAsync();

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpGet("revenue/export")]
    public async Task<IActionResult> ExportMonthlyRevenues()
    {
        logger.LogInformation("Exporting monthly revenues");
        var result = await saleService.ExportMonthlyRevenuesToCsvAsync();

        if (result.IsSuccess)
        {
            return CsvFile(result.Value, "revenue.csv");
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpGet("top-products")]
    public async Task<ActionResult<IEnumerable<TopProduct>>> GetTopProducts(
        [FromQuery, Range(1, 50)] int count = 5
    )
    {
        logger.LogInformation("Getting top {Count} products", count);
        var result = await saleService.GetTopProductsAsync(count);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpGet("top-products/export")]
    public async Task<IActionResult> ExportTopProducts([FromQuery, Range(1, 50)] int count = 5)
    {
        logger.LogInformation("Exporting top {Count} products", count);
        var result = await saleService.ExportTopProductsToCsvAsync(count);

        if (result.IsSuccess)
        {
            return CsvFile(result.Value, "top-products.csv");
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<SalesDashboard>> GetDashboard()
    {
        logger.LogInformation("Getting sales dashboard");
        var result = await saleService.GetDashboardAsync();

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(statusCode: StatusCodes.Status500InternalServerError);
    }

    private FileContentResult CsvFile(string csv, string fileName)
    {
        byte[] content = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv)];
        return File(content, "text/csv", fileName);
    }
}
