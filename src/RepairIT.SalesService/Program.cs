using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService;
using RepairIT.SalesService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<SaleContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("SaleDatabase"))
);

builder.Services.AddScoped<ISaleService, SaleService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SaleContext>();

    context.Database.Migrate();

    if (!context.Sales.Any())
    {
        context.Sales.AddRange(SaleSeed.Sales());
        context.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
