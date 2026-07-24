using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoomController(IRoomLogic logic) : Controller
    {
        [HttpGet(Name = "GetRoomsByHotelId")]
        public async Task<IEnumerable<RoomDto>> GetRoomsByHotelId(int hotelId)
        {
            return await logic.GetRoomsByHotelIdAsync(hotelId);
        }
    }
}
