using BusinessLogic.Database;
using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Logic
{
    public class HotelLogic(HotelContext context) : IHotelLogic
    {
        public async Task<List<HotelDto>> GetHotelsAsync()
        {
            return await context.Hotels.Select(h => new HotelDto
            {
                Id = h.Id,
                Address = h.Address,
                Description = h.Description,
                Name = h.Name,
            }).ToListAsync();
        }

        public async Task<List<HotelDto>> GetHotelsByNameAsync(string searchTerm)
        {
            return await context.Hotels
                .Where(h => h.Name.ToUpper().Contains(searchTerm.ToUpper()))
                .Select(h => new HotelDto
                {
                    Id = h.Id,
                    Address = h.Address,
                    Description = h.Description,
                    Name = h.Name,
                }).ToListAsync();
        }
    }
}
