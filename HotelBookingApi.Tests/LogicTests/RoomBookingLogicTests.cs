using BusinessLogic.DTOs;
using BusinessLogic.Logic;
using BusinessLogic.Models;
using BusinessLogic.Tests.Shared;

namespace BusinessLogic.Tests.LogicTests
{
    public class RoomBookingLogicTests
    {
        public RoomBookingLogicTests()
        {
        }

        [Fact]
        public async Task When_StartDateEarlierThanToday_Then_ThrowException()
        {
            using (var db = new SqliteFixture())
            {
                // Arrange
                var context = db.Context;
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
            using (var db = new SqliteFixture())
            {
                // Arrange
                var context = db.Context;
                RoomType singleRoomType = new() { RoomTypeName = "Single" };
                context.RoomTypes.AddRange(singleRoomType);

                Hotel hotel1 = new() { Name = "Hotel 10", Address = "Address 1", Description = "Description 1" };
                context.Hotels.AddRange(hotel1);

                Room h1r1 = new() { Name = "H1R1", MaxOccupancy = 1, Hotel = hotel1, RoomType = singleRoomType, };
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

        [Fact]
        public async Task When_BookingGuestCountExceedsRoomCapacity_Then_ThrowException()
        {
            using (var db = new SqliteFixture())
            {
                // Arrange
                var context = db.Context;
                RoomType singleRoomType = new() { RoomTypeName = "Single" };
                context.RoomTypes.AddRange(singleRoomType);

                Hotel hotel1 = new() { Name = "Hotel 10", Address = "Address 1", Description = "Description 1" };
                context.Hotels.AddRange(hotel1);

                Room h1r1 = new() { Name = "H1R1", MaxOccupancy = 1, Hotel = hotel1, RoomType = singleRoomType, };
                context.Rooms.AddRange(h1r1);

                context.SaveChanges();
                RoomBookingDto booking = new RoomBookingDto
                {
                    Room = h1r1.Name,
                    GuestCount = 2,
                    StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3))
                };
                RoomBookingLogic cut = new RoomBookingLogic(context);

                // Act
                // Assert
                await Assert.ThrowsAsync<ArgumentException>(async () => await cut.BookRoomAsync(booking));
            }
        }

        [Fact]
        public async Task When_ChangingRoomDuringStay_Then_ThrowException()
        {
            using (var db = new SqliteFixture())
            {
                // Arrange
                var context = db.Context;
                RoomType singleRoomType = new() { RoomTypeName = "Single" };
                context.RoomTypes.AddRange(singleRoomType);

                Hotel hotel1 = new() { Name = "Hotel 10", Address = "Address 1", Description = "Description 1" };
                context.Hotels.AddRange(hotel1);

                Room h1r1 = new() { Name = "H1R1", MaxOccupancy = 1, Hotel = hotel1, RoomType = singleRoomType, };
                context.Rooms.AddRange(h1r1);

                RoomBooking rb1 = new()
                {
                    Room = h1r1,
                    StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1)),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(6)),
                    GuestCount = 1,
                };
                context.RoomBookings.Add(rb1);
                context.SaveChanges();

                RoomBookingDto booking = new RoomBookingDto
                {
                    Room = h1r1.Name,
                    StartDate = DateOnly.FromDateTime(DateTime.Today),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                };
                RoomBookingLogic cut = new RoomBookingLogic(context);

                // Act
                // Assert
                await Assert.ThrowsAsync<ArgumentException>(async () => await cut.BookRoomAsync(booking));
            }
        }

        [Fact]
        public async Task When_SearchingForRoomsBetweenDates_Then_ReturnAvailableRoomsOnly()
        {
            using (var db = new SqliteFixture())
            {
                // Arrange
                var context = db.Context;
                short searchForGuestCount = 2;
                RoomType singleRoomType = new() { RoomTypeName = "Single" };
                context.RoomTypes.AddRange(singleRoomType);

                Hotel hotel1 = new() { Name = "Hotel 10", Address = "Address 1", Description = "Description 1" };
                context.Hotels.AddRange(hotel1);

                Room h1r1 = new() { Name = "H1R1", MaxOccupancy = 2, Hotel = hotel1, RoomType = singleRoomType, }; // Show as available
                Room h1r2 = new() { Name = "H1R2", MaxOccupancy = 2, Hotel = hotel1, RoomType = singleRoomType, }; // Room already booked for dates.
                Room h1r3 = new() { Name = "H1R3", MaxOccupancy = 3, Hotel = hotel1, RoomType = singleRoomType, }; // Show as available
                Room h1r4 = new() { Name = "H1R4", MaxOccupancy = 1, Hotel = hotel1, RoomType = singleRoomType, }; // Guest limit will exceed max occupancy.
                context.Rooms.AddRange(h1r1, h1r2, h1r3, h1r4);

                RoomBooking rb1 = new()
                {
                    Room = h1r2,
                    StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(6)),
                    GuestCount = 1,
                };
                context.RoomBookings.Add(rb1);
                context.SaveChanges();

                RoomBookingDto booking = new RoomBookingDto
                {
                    Room = h1r1.Name,
                    StartDate = DateOnly.FromDateTime(DateTime.Today),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                };
                RoomBookingLogic cut = new RoomBookingLogic(context);

                // Act
                var rooms = await cut.FindAvailableRoomsBetweenDates(
                    new FindRoomRequestDto()
                    {
                        StartDate = DateOnly.FromDateTime(DateTime.Today),
                        EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                        HotelName = hotel1.Name,
                        GuestCount = searchForGuestCount
                    });

                // Assert
                Assert.Equal(2, rooms.Count);
                Assert.Equal("H1R1", rooms[0].Name);
                Assert.Equal("H1R3", rooms[1].Name);
            }
        }

        [Fact]
        public async Task When_SearchingForRoomsBetweenDates_And_NoRoomsAvailable_Then_ReturnError()
        {
            using (var db = new SqliteFixture())
            {
                // Arrange
                var context = db.Context;
                short searchForGuestCount = 2;
                RoomType singleRoomType = new() { RoomTypeName = "Single" };
                context.RoomTypes.AddRange(singleRoomType);

                Hotel hotel1 = new() { Name = "Hotel 10", Address = "Address 1", Description = "Description 1" };
                context.Hotels.AddRange(hotel1);

                Room h1r1 = new() { Name = "H1R2", MaxOccupancy = 2, Hotel = hotel1, RoomType = singleRoomType, }; // Room already booked for dates.
                context.Rooms.AddRange(h1r1);

                RoomBooking rb1 = new()
                {
                    Room = h1r1,
                    StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(6)),
                    GuestCount = 1,
                };
                context.RoomBookings.Add(rb1);
                context.SaveChanges();

                RoomBookingDto booking = new RoomBookingDto
                {
                    Room = h1r1.Name,
                    StartDate = DateOnly.FromDateTime(DateTime.Today),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                };
                RoomBookingLogic cut = new RoomBookingLogic(context);

                // Act
                // Assert
                await Assert.ThrowsAsync<InvalidOperationException>(async () => await cut.FindAvailableRoomsBetweenDates(
                    new FindRoomRequestDto()
                    {
                        StartDate = DateOnly.FromDateTime(DateTime.Today),
                        EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                        HotelName = hotel1.Name,
                        GuestCount = searchForGuestCount
                    }));
            }
        }

        [Fact]
        public async Task When_RoomAvailableAndBookingIsPossible_Then_BookRoomSuccessfully()
        {
            using (var db = new SqliteFixture())
            {
                // Arrange
                var context = db.Context;
                RoomType singleRoomType = new() { RoomTypeName = "Single" };
                context.RoomTypes.AddRange(singleRoomType);

                Hotel hotel1 = new() { Name = "Hotel 10", Address = "Address 1", Description = "Description 1" };
                context.Hotels.AddRange(hotel1);

                Room h1r1 = new() { Name = "H1R1", MaxOccupancy = 1, Hotel = hotel1, RoomType = singleRoomType, };
                context.Rooms.AddRange(h1r1);
                context.SaveChanges();
                RoomBookingDto booking = new RoomBookingDto
                {
                    Room = h1r1.Name,
                    StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3)),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
                };
                RoomBookingLogic cut = new RoomBookingLogic(context);

                // Act
                int bookingId = await cut.BookRoomAsync(booking);

                // Assert
                Assert.True(bookingId > 0);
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
