using BusinessLogic.Database;
using BusinessLogic.Interfaces;
using BusinessLogic.Logic;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<HotelContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("HotelDatabase")));
await AddDependencies(builder.Services);
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await SeedDBAsync(scope);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

static async Task AddDependencies(IServiceCollection services)
{
    services.AddScoped<IAdminLogic, AdminLogic>();
    services.AddScoped<IHotelLogic, HotelLogic>();
    services.AddScoped<IRoomLogic, RoomLogic>();
    services.AddScoped<IRoomBookingLogic, RoomBookingLogic>();
    return;
}

static async Task SeedDBAsync(IServiceScope scope)
{
    var context = scope.ServiceProvider.GetRequiredService<HotelContext>();
    context.Database.Migrate();

    if (!await context.RoomTypes.AnyAsync())
    {
        var adminLogic = scope.ServiceProvider.GetRequiredService<IAdminLogic>();
        await adminLogic.ResetDataAsync();
    }
}
