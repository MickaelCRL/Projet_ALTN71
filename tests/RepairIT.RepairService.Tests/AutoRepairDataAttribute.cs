using AutoFixture;
using AutoFixture.Xunit2;

namespace RepairIT.RepairService.Tests;

public class AutoRepairDataAttribute()
    : AutoDataAttribute(() =>
    {
        var fixture = new Fixture();
        fixture.Customize<DateOnly>(c => c.FromFactory<DateTime>(DateOnly.FromDateTime));
        return fixture;
    });
