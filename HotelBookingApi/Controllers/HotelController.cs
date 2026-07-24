using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HotelController(IHotelLogic logic) : Controller
    {
        [HttpGet(Name = "GetHotels")]
        public async Task<IEnumerable<HotelDto>> GetHotels()
        {
            return await logic.GetHotelsAsync();
        }
    }
}
