using BusinessLogic.DTOs;

namespace BusinessLogic.Interfaces
{
    public interface IRoomLogic
    {
        public Task<List<RoomDto>> GetRoomsByHotelIdAsync(int hotelId);
    }
}
