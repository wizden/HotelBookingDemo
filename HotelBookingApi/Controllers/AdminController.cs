using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AdminController(IAdminLogic logic) : Controller
    {
        [HttpDelete("ResetData")]
        public async Task<bool> ResetData()
        {
            return await logic.ResetDataAsync();
        }
    }
}
