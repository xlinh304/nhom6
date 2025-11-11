using nhom6.Models;

namespace nhom6.Repositories1
{
    public interface IRoomRepository : IRepository<Room>
    {
        Task<IEnumerable<Room>> GetAvailableRoomsAsync();
        Task<IEnumerable<Room>> GetRoomsByTypeAsync(int roomTypeId);
        Task<IEnumerable<Room>> GetRoomsByFloorAsync(int floor);
        Task<IEnumerable<Room>> GetAvailableRoomsByTypeAsync(int roomTypeId, DateTime checkIn, DateTime checkOut);
        Task<Room?> GetByRoomNumberAsync(string roomNumber);
        Task<Room?> GetByIdWithDetailsAsync(int id);
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null);
    }
}
