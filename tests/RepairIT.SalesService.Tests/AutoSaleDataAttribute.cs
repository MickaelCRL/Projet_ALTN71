using AutoFixture;
using AutoFixture.Xunit2;

namespace RepairIT.SalesService.Tests;

public class AutoSaleDataAttribute()
    : AutoDataAttribute(() =>
    {
        var fixture = new Fixture();
        fixture.Customize<DateOnly>(c => c.FromFactory<DateTime>(DateOnly.FromDateTime));
        return fixture;
    });
