using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService;
using RepairIT.RepairService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<RepairContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("RepairDatabase"))
);

builder.Services.AddScoped<IRepairService, RepairService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RepairContext>();

    context.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
