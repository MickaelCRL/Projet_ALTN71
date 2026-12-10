using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.RepairService.Controllers;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Repairs;
using RepairIT.Shared.Results;
using Shouldly;

namespace RepairIT.RepairService.Tests;

public class RepairsControllerTests
{
    private readonly Mock<IRepairService> _repairServiceMock;
    private readonly RepairsController _repairsController;

    public RepairsControllerTests()
    {
        _repairServiceMock = new Mock<IRepairService>();
        _repairsController = new RepairsController(
            _repairServiceMock.Object,
            NullLogger<RepairsController>.Instance
        );
    }

    #region GetAll

    [Theory, AutoRepairData]
    public async Task GetAll_RepairsExist_ReturnOk(List<Repair> repairs)
    {
        // Arrange
        _repairServiceMock
            .Setup(s => s.GetAllAsync())
            .ReturnsAsync(Result.Success<IEnumerable<Repair>>(repairs));

        // Act
        var response = await _repairsController.GetAll();

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(repairs);
    }

    #endregion

    #region GetById

    [Theory, AutoRepairData]
    public async Task GetById_RepairExist_ReturnOk(Repair repair)
    {
        // Arrange
        _repairServiceMock.Setup(s => s.GetByIdAsync(repair.Id)).ReturnsAsync(repair);

        // Act
        var response = await _repairsController.GetById(repair.Id);

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(repair);
    }

    [Theory, AutoRepairData]
    public async Task GetById_RepairNotExist_ReturnNotFound(Guid id)
    {
        // Arrange
        _repairServiceMock
            .Setup(s => s.GetByIdAsync(id))
            .ReturnsAsync(RepairErrors.CouldNotFindRepairById);

        // Act
        var response = await _repairsController.GetById(id);

        // Assert
        response.Result.ShouldBeOfType<NotFoundResult>();
    }

    #endregion

    #region Add

    [Theory, AutoRepairData]
    public async Task Add_NewRepair_ReturnCreated(Repair repair)
    {
        // Arrange
        _repairServiceMock.Setup(s => s.AddAsync(repair)).ReturnsAsync(repair);

        // Act
        var response = await _repairsController.Add(repair);

        // Assert
        var createdResult = response.Result.ShouldBeOfType<CreatedAtActionResult>();
        createdResult.ActionName.ShouldBe(nameof(RepairsController.GetById));
        createdResult.Value.ShouldBe(repair);
    }

    #endregion

    #region Close

    [Theory, AutoRepairData]
    public async Task Close_OpenRepair_ReturnOk(Repair repair)
    {
        // Arrange
        _repairServiceMock.Setup(s => s.CloseAsync(repair.Id)).ReturnsAsync(repair);

        // Act
        var response = await _repairsController.Close(repair.Id);

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(repair);
    }

    [Theory, AutoRepairData]
    public async Task Close_RepairNotExist_ReturnNotFound(Guid id)
    {
        // Arrange
        _repairServiceMock
            .Setup(s => s.CloseAsync(id))
            .ReturnsAsync(RepairErrors.CouldNotFindRepairById);

        // Act
        var response = await _repairsController.Close(id);

        // Assert
        response.Result.ShouldBeOfType<NotFoundResult>();
    }

    [Theory, AutoRepairData]
    public async Task Close_RepairAlreadyClosed_ReturnConflict(Guid id)
    {
        // Arrange
        _repairServiceMock
            .Setup(s => s.CloseAsync(id))
            .ReturnsAsync(RepairErrors.RepairAlreadyClosed);

        // Act
        var response = await _repairsController.Close(id);

        // Assert
        response.Result.ShouldBeOfType<ConflictObjectResult>();
    }

    #endregion
}
