using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using RepairIT.Shared.Repairs;
using Shouldly;

namespace RepairIT.RepairService.Tests;

public class RepairServiceTests
{
    private readonly Mock<RepairContext> _repairContextMock;
    private readonly Services.RepairService _repairService;

    public RepairServiceTests()
    {
        _repairContextMock = new Mock<RepairContext>(new DbContextOptions<RepairContext>());
        _repairService = new Services.RepairService(_repairContextMock.Object);
    }

    #region GetAll

    [Theory, AutoRepairData]
    public async Task GetAllAsync_RepairsExist_ReturnAllRepairs(List<Repair> repairs)
    {
        // Arrange
        _repairContextMock.Setup(c => c.Repairs).ReturnsDbSet(repairs);

        // Act
        var result = await _repairService.GetAllAsync();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(repairs);
    }

    #endregion

    #region GetById

    [Theory, AutoRepairData]
    public async Task GetByIdAsync_RepairExist_ReturnRepair(Repair repair)
    {
        // Arrange
        _repairContextMock.Setup(c => c.Repairs).ReturnsDbSet([repair]);

        // Act
        var result = await _repairService.GetByIdAsync(repair.Id);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(repair);
    }

    [Theory, AutoRepairData]
    public async Task GetByIdAsync_RepairNotExist_ReturnFailure(Guid id)
    {
        // Arrange
        _repairContextMock.Setup(c => c.Repairs).ReturnsDbSet([]);

        // Act
        var result = await _repairService.GetByIdAsync(id);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBe(RepairErrors.CouldNotFindRepairById);
    }

    #endregion

    #region Add

    [Theory, AutoRepairData]
    public async Task AddAsync_ValidRepair_RegisterRepair(Repair repair)
    {
        // Arrange
        _repairContextMock.Setup(c => c.Repairs.Add(It.IsAny<Repair>()));

        // Act
        var result = await _repairService.AddAsync(repair);

        // Assert
        _repairContextMock.Verify(c => c.Repairs.Add(repair), Times.Once);
        _repairContextMock.Verify(c => c.SaveChangesAsync(default), Times.Once);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Status.ShouldBe(RepairStatus.Pending);
    }

    #endregion

    #region Close

    [Theory, AutoRepairData]
    public async Task CloseAsync_OpenRepair_CloseRepair(Repair repair)
    {
        // Arrange
        _repairContextMock.Setup(c => c.Repairs).ReturnsDbSet([repair]);

        // Act
        var result = await _repairService.CloseAsync(repair.Id);

        // Assert
        _repairContextMock.Verify(c => c.SaveChangesAsync(default), Times.Once);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Status.ShouldBe(RepairStatus.Completed);
        result.Value.ClosingDate.ShouldBe(DateOnly.FromDateTime(DateTime.Today));
    }

    [Theory, AutoRepairData]
    public async Task CloseAsync_RepairAlreadyClosed_ReturnFailure(Repair repair)
    {
        // Arrange
        repair.Close();
        _repairContextMock.Setup(c => c.Repairs).ReturnsDbSet([repair]);

        // Act
        var result = await _repairService.CloseAsync(repair.Id);

        // Assert
        _repairContextMock.Verify(c => c.SaveChangesAsync(default), Times.Never);

        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBe(RepairErrors.RepairAlreadyClosed);
    }

    [Theory, AutoRepairData]
    public async Task CloseAsync_RepairNotExist_ReturnFailure(Guid id)
    {
        // Arrange
        _repairContextMock.Setup(c => c.Repairs).ReturnsDbSet([]);

        // Act
        var result = await _repairService.CloseAsync(id);

        // Assert
        _repairContextMock.Verify(c => c.SaveChangesAsync(default), Times.Never);

        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBe(RepairErrors.CouldNotFindRepairById);
    }

    #endregion
}
