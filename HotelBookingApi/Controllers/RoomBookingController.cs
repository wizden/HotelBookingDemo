using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoomBookingController(IRoomBookingLogic logic) : Controller
    {
        [HttpPost("CreateRoomBooking")]
        public async Task<string> CreateRoomBooking(RoomBookingDto roomBookingDto)
        {
            int bookingId = await logic.BookRoomAsync(roomBookingDto);
            return $"Room successfully booked. Booking id: {bookingId}";
        }

        [HttpGet("FindRooms")]
        public async Task<IEnumerable<RoomDto>> GetHotelsByName(DateOnly startDate, DateOnly endDate, string hotelName, short guestCount)
        {
            FindRoomRequestDto findRoomRequestDto = new() { StartDate = startDate, EndDate = endDate, HotelName = hotelName, GuestCount = guestCount, };
            return await logic.FindAvailableRoomsBetweenDatesAsync(findRoomRequestDto);
        }

        [HttpGet("GetBookingById")]
        public async Task<RoomBookingDto> GetBookingById(int bookingId)
        {
            return await logic.GetBookingByIdAsync(bookingId);
        }
    }
}
