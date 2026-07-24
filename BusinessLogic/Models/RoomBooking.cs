using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Models
{
    public class RoomBooking
    {
        private DateOnly startDate = DateOnly.FromDateTime(DateTime.Today);
        private DateOnly endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        [Key]
        public int Id { get; set; }

        [Required]
        public string MainGuestName { get; set; } = string.Empty;

        [Required]
        public int GuestCount { get; set; }

        public string? AdditionalGuestNames { get; set; }

        [Required]
        public DateOnly StartDate
        {
            get
            {
                return startDate;
            }

            set
            {
                endDate = value.AddDays(1);
                startDate = value;
            }
        }

        [Required]
        public DateOnly EndDate
        {
            get
            {
                return endDate;
            }

            set
            {
                ThrowForInvalidStartAndEndDates(StartDate, value);
                endDate = value;
            }
        }

        [Required]
        public Room Room { get; set; } = new();

        private static void ThrowForInvalidStartAndEndDates(DateOnly inputStartDate, DateOnly inputEndDate)
        {
            if (inputStartDate.CompareTo(inputEndDate) > 0)
            {
                throw new InvalidOperationException("Start date cannot be later than end date.");
            }

            if (inputStartDate.CompareTo(inputEndDate) == 0)
            {
                throw new InvalidOperationException("Start date cannot be same as end date.");
            }
        }
    }
}
