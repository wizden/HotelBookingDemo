using BusinessLogic.Database;
using BusinessLogic.Interfaces;
using BusinessLogic.Logic;
using BusinessLogic.Models;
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
    var db = scope.ServiceProvider.GetRequiredService<HotelContext>();
    db.Database.Migrate();
    await SeedDBAsync(db);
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
    services.AddScoped<IHotelLogic, HotelLogic>();
    services.AddScoped<IRoomLogic, RoomLogic>();
    services.AddScoped<IRoomBookingLogic, RoomBookingLogic>();
    return;
}

static async Task SeedDBAsync(HotelContext context)
{
    if (!await context.RoomTypes.AnyAsync())
    {
        // Empty DB.
        Console.WriteLine("Seeding database for first run.");
        RoomType singleRoomType = new() { Id = 1, RoomTypeName = "Single" };
        RoomType doubleRoomType = new() { Id = 2, RoomTypeName = "Double" };
        RoomType deluxeRoomType = new() { Id = 3, RoomTypeName = "Deluxe" };
        await context.RoomTypes.AddRangeAsync(singleRoomType, doubleRoomType, deluxeRoomType);

        Hotel hotel1 = new() { Id = 1, Name = "Hotel 1", Address = "Address 1", Description = "Description 1" };
        Hotel hotel2 = new() { Id = 2, Name = "Hotel 2", Address = "Address 2", Description = "Description 2" };
        await context.Hotels.AddRangeAsync(hotel1, hotel2);

        string sampleRoomDescription = "This is a good room for a comfortable stay.";
        Room h1r1 = new() { Id = 1, Name = "H1R1", Description = sampleRoomDescription, MaxOccupancy = 1, Hotel = hotel1, RoomType = singleRoomType, };
        Room h1r2 = new() { Id = 2, Name = "H1R2", Description = sampleRoomDescription, MaxOccupancy = 1, Hotel = hotel1, RoomType = singleRoomType, };
        Room h1r3 = new() { Id = 3, Name = "H1R3", Description = sampleRoomDescription, MaxOccupancy = 2, Hotel = hotel1, RoomType = doubleRoomType, };
        Room h1r4 = new() { Id = 4, Name = "H1R4", Description = sampleRoomDescription, MaxOccupancy = 2, Hotel = hotel1, RoomType = doubleRoomType, };
        Room h1r5 = new() { Id = 5, Name = "H1R5", Description = sampleRoomDescription, MaxOccupancy = 4, Hotel = hotel1, RoomType = deluxeRoomType, };
        Room h1r6 = new() { Id = 6, Name = "H1R6", Description = sampleRoomDescription, MaxOccupancy = 4, Hotel = hotel1, RoomType = deluxeRoomType, };
        Room h2r1 = new() { Id = 7, Name = "H2R1", Description = sampleRoomDescription, MaxOccupancy = 1, Hotel = hotel2, RoomType = singleRoomType, };
        Room h2r2 = new() { Id = 8, Name = "H2R2", Description = sampleRoomDescription, MaxOccupancy = 1, Hotel = hotel2, RoomType = singleRoomType, };
        Room h2r3 = new() { Id = 9, Name = "H2R3", Description = sampleRoomDescription, MaxOccupancy = 2, Hotel = hotel2, RoomType = doubleRoomType, };
        Room h2r4 = new() { Id = 10, Name = "H2R4", Description = sampleRoomDescription, MaxOccupancy = 2, Hotel = hotel2, RoomType = doubleRoomType, };
        Room h2r5 = new() { Id = 11, Name = "H2R5", Description = sampleRoomDescription, MaxOccupancy = 4, Hotel = hotel2, RoomType = deluxeRoomType, };
        Room h2r6 = new() { Id = 12, Name = "H2R6", Description = sampleRoomDescription, MaxOccupancy = 4, Hotel = hotel2, RoomType = deluxeRoomType, };
        await context.Rooms.AddRangeAsync(
            h1r1, h1r2, h1r3, h1r4, h1r5, h1r6,
            h2r1, h2r2, h2r3, h2r4, h2r5, h2r6
            );

        RoomBooking rb1 = new() { Id = 1, StartDate = DateOnly.FromDateTime(new DateTime(2026, 08, 15)), EndDate = DateOnly.FromDateTime(new DateTime(2026, 08, 17)), MainGuestName = "Main Guest 1", AdditionalGuestNames = "Additional Guest 1", GuestCount = 1, Room = h1r1 };
        RoomBooking rb2 = new() { Id = 2, StartDate = DateOnly.FromDateTime(new DateTime(2026, 08, 25)), EndDate = DateOnly.FromDateTime(new DateTime(2026, 08, 30)), MainGuestName = "Main Guest 2", AdditionalGuestNames = "Additional Guest 2", GuestCount = 1, Room = h2r1 };
        await context.RoomBookings.AddRangeAsync(rb1, rb2);

        await context.SaveChangesAsync();
    }
}
