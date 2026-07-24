using BusinessLogic.Models;

namespace BusinessLogic.Tests.LogicTests
{
    public class RoomBookingTests
    {
        private readonly RoomBooking cut;
        public RoomBookingTests()
        {
            cut = new RoomBooking();
        }

        [Fact]
        public void When_StartDateSameAsEndDate_Then_ThrowException()
        {
            // Arrange
            cut.StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

            // Act
            var result = Record.Exception(() =>
            {
                cut.EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
            });

            // Assert
            Assert.Equal("Start date cannot be same as end date.", result.Message);
        }

        [Fact]
        public void When_EndDateEarlierThanStartDate_Then_ThrowException()
        {
            // Arrange
            cut.StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

            // Act
            var result = Record.Exception(() =>
            {
                cut.EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-2));
            });

            // Assert
            Assert.Equal("Start date cannot be later than end date.", result.Message);
        }
    }
}
