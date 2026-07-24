using BusinessLogic.Database;
using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using BusinessLogic.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Logic
{
    public class RoomBookingLogic(HotelContext context) : IRoomBookingLogic
    {
        public async Task<int> BookRoomAsync(RoomBookingDto roomBookingDto)
        {
            if (roomBookingDto.StartDate < DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException("Start date cannot be earlier than today.");
            }

            Room room = context.Rooms.Where(r => r.Name == roomBookingDto.Room).Single();

            if (roomBookingDto.GuestCount > room.MaxOccupancy)
            {
                throw new ArgumentException($"Room occupancy is limited to a maximum of {room.MaxOccupancy} guests.");
            }

            List<RoomBooking> roomBookings = await context.RoomBookings.Where(rm =>
                rm.Room.Id == room.Id
                //&& rm.StartDate >= DateOnly.FromDateTime(DateTime.Today)
                )
                .ToListAsync();

            if (roomBookings.Any(rb =>
                (rb.StartDate.CompareTo(roomBookingDto.StartDate) <= 0 && rb.EndDate.CompareTo(roomBookingDto.StartDate) >= 0)
                || (rb.StartDate.CompareTo(roomBookingDto.EndDate) <= 0 && rb.EndDate.CompareTo(roomBookingDto.EndDate) >= 0)
                ))
            {
                throw new ArgumentException("Room is already booked for those days.");
            }

            RoomBooking booking = new()
            {
                MainGuestName = roomBookingDto.MainGuestName,
                Room = room,
                AdditionalGuestNames = roomBookingDto.AdditionalGuestNames,
                StartDate = roomBookingDto.StartDate,
                EndDate = roomBookingDto.EndDate,
                GuestCount = roomBookingDto.GuestCount,
            };

            await context.RoomBookings.AddAsync(booking);
            await context.SaveChangesAsync();
            return await Task.FromResult(booking.Id);
        }

        public async Task<List<RoomDto>> FindAvailableRoomsBetweenDates(FindRoomRequestDto findRoomRequestDto)
        {
            int? hotelId = context.Hotels.Where(h => h.Name.ToUpper() == findRoomRequestDto.HotelName.ToUpper())
                .FirstOrDefault()?.Id;

            if (hotelId == null)
            {
                throw new ArgumentException($"Unable to find hotel by name: {findRoomRequestDto.HotelName}");
            }

            var unavailableRoomIds = await context.RoomBookings
                .Where(rb => rb.Room != null && rb.Room.Hotel != null && rb.Room.Hotel.Id == hotelId
                    && ((findRoomRequestDto.StartDate.CompareTo(rb.StartDate) >= 0 && findRoomRequestDto.StartDate.CompareTo(rb.EndDate) <= 0)
                        || ((findRoomRequestDto.EndDate.CompareTo(rb.StartDate) >= 0 && findRoomRequestDto.EndDate.CompareTo(rb.EndDate) <= 0)))
                ).Select(rb => rb.Room.Id)
                .ToListAsync();

            var availableRooms = context.Rooms.Where(r => r.MaxOccupancy >= findRoomRequestDto.GuestCount
                && r.Hotel != null && r.Hotel.Id == hotelId
                && !unavailableRoomIds.Contains(r.Id));

            var retVal = availableRooms.Select(r => new RoomDto
            {
                RoomType = r.RoomType != null ? r.RoomType.RoomTypeName : string.Empty,
                Description = r.Description,
                Hotel = r.Hotel != null ? r.Hotel.Name : string.Empty,
                Name = r.Name,
                MaxOccupancy = r.MaxOccupancy,
            }).ToList();

            if (retVal.Count <= 0)
            {
                throw new InvalidOperationException("No rooms available.");
            }

            return retVal;
        }

        public async Task<RoomBookingDto> GetBookingByIdAsync(int bookingId)
        {
            RoomBooking roomBooking = await context.RoomBookings.SingleAsync(rb => rb.Id == bookingId);
            return new RoomBookingDto
            {
                AdditionalGuestNames = roomBooking.AdditionalGuestNames,
                EndDate = roomBooking.EndDate,
                GuestCount = roomBooking.GuestCount,
                MainGuestName = roomBooking.MainGuestName,
                Room = roomBooking.Room.Name ?? string.Empty,
                StartDate = roomBooking.StartDate,
            };
        }
    }
}
