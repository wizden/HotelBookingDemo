using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.DTOs
{
    public class FindRoomRequestDto
    {
        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        [Required]
        public string HotelName { get; set; }

        [Required]
        public short GuestCount { get; set; }
    }
}
