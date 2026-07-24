using BusinessLogic.DTOs;
using BusinessLogic.Logic;
using BusinessLogic.Models;
using BusinessLogic.Tests.Shared;

namespace BusinessLogic.Tests.LogicTests
{
    public class RoomBookingLogicTests : IClassFixture<SqliteFixture>
    {
        private readonly SqliteFixture _fixture;

        public RoomBookingLogicTests(SqliteFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task When_StartDateEarlierThanToday_Then_ThrowException()
        {
            using (var context = _fixture.CreateContext())
            {
                // Arrange
                RoomBookingDto booking = new RoomBookingDto { StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1)) };
                RoomBookingLogic cut = new RoomBookingLogic(context);

                // Act
                // Assert
                await Assert.ThrowsAsync<ArgumentException>(async () => await cut.BookRoomAsync(booking));
            }
        }

        [Fact]
        public async Task When_RoomAlreadyBookedForStartDate_Then_ThrowException()
        {
            // Arrange
            using (var context = _fixture.CreateContext())
            {
                RoomType singleRoomType = new() { Id = 1, RoomTypeName = "Single" };
                context.RoomTypes.AddRange(singleRoomType);

                Hotel hotel1 = new() { Id = 1, Name = "Hotel 10", Address = "Address 1", Description = "Description 1" };
                context.Hotels.AddRange(hotel1);

                Room h1r1 = new() { Id = 1, Name = "H1R1", MaxOccupancy = 1, Hotel = hotel1, RoomType = singleRoomType, };
                context.Rooms.AddRange(h1r1);

                context.RoomBookings.Add(new RoomBooking
                {
                    StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
                    MainGuestName = Guid.NewGuid().ToString(),
                    GuestCount = 1,
                    Room = h1r1,
                });
                context.SaveChanges();
                RoomBookingDto booking = new RoomBookingDto
                {
                    Room = h1r1.Name,
                    StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3))
                };
                RoomBookingLogic cut = new RoomBookingLogic(context);

                // Act
                // Assert
                await Assert.ThrowsAsync<ArgumentException>(async () => await cut.BookRoomAsync(booking));
            }

        }

        public async Task TemplateTestMethod()
        {
            // Arrange

            // Act

            // Assert

        }

    }
}
