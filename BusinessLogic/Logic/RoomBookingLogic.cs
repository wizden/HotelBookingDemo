using BusinessLogic.Database;
using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using BusinessLogic.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Logic
{
    public class RoomBookingLogic(HotelContext context) : IRoomBookingLogic
    {
        public async Task<int> BookRoomAsync(RoomBookingDto roomBooking)
        {
            if (roomBooking.StartDate < DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException("Start date cannot be earlier than today.");
            }

            Room room = context.Rooms.Where(r => r.Name == roomBooking.Room).Single();

            List<RoomBooking> roomBookings = await context.RoomBookings.Where(rm =>
                rm.Room.Id == room.Id
                && rm.StartDate >= DateOnly.FromDateTime(DateTime.Today))
                .ToListAsync();

            if (roomBookings.Any(rb =>
                (rb.StartDate.CompareTo(roomBooking.StartDate) <= 0 && rb.EndDate.CompareTo(roomBooking.StartDate) >= 0)
                || (rb.StartDate.CompareTo(roomBooking.EndDate) <= 0 && rb.EndDate.CompareTo(roomBooking.EndDate) >= 0)
                ))
            {
                throw new ArgumentException("Room is already booked for those days.");
            }

            return await Task.FromResult(0);
        }
    }
}
