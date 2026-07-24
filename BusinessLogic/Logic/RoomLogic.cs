using BusinessLogic.Database;
using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Logic
{
    public class RoomLogic(HotelContext context) : IRoomLogic
    {
        public async Task<List<RoomDto>> GetRoomsByHotelIdAsync(int hotelId)
        {
            return await context.Rooms.Where(r => r.Hotel != null && r.Hotel.Id == hotelId)
                .Select(r => new RoomDto
                {
                    Id = r.Id,
                    RoomType = r.RoomType != null ? r.RoomType.RoomTypeName : "Unknown Room Type",
                    Description = r.Description,
                    Hotel = r.Hotel != null ? r.Hotel.Name : "Unknown Hotel",
                    MaxOccupancy = r.MaxOccupancy,
                    Name = r.Name,
                }).ToListAsync();
        }
    }
}
