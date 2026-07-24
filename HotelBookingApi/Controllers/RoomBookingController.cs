using BusinessLogic.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoomBookingController : Controller
    {
        [HttpPost(Name = "CreateRoomBooking")]
        public IActionResult CreateRoomBooking(RoomBookingDto roomBookingDto)
        {
            return View();
        }
    }
}
