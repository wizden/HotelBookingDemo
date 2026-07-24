using BusinessLogic.DTOs;

namespace BusinessLogic.Interfaces
{
    public interface IHotelLogic
    {
        public Task<List<HotelDto>> GetHotelsAsync();
    }
}
