using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HotelController(IHotelLogic logic) : Controller
    {
        [HttpGet("GetHotels")]
        public async Task<IEnumerable<HotelDto>> GetHotels()
        {
            return await logic.GetHotelsAsync();
        }

        [HttpGet("Name/{name}")]
        public async Task<IEnumerable<HotelDto>> GetHotelsByName(string name)
        {
            return await logic.GetHotelsByNameAsync(name);
        }
    }
}
