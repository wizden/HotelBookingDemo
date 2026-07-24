using BusinessLogic.DTOs;

namespace BusinessLogic.Interfaces
{
    public interface IRoomBookingLogic
    {
        public Task<int> BookRoomAsync(RoomBookingDto roomBooking);
    }
}
