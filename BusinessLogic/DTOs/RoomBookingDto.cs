namespace BusinessLogic.DTOs
{
    public class RoomBookingDto
    {
        public string MainGuestName { get; set; } = string.Empty;

        public int GuestCount { get; set; }

        public string? AdditionalGuestNames { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public string Room { get; set; } = string.Empty;
    }
}
