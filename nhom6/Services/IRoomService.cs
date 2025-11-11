using nhom6.Models;

namespace nhom6.Services
{
    public interface IRoomService
    {
        // Room Types
        Task<IEnumerable<RoomType>> GetAllRoomTypesAsync();
        Task<IEnumerable<RoomType>> GetActiveRoomTypesAsync();
        Task<RoomType?> GetRoomTypeByIdAsync(int id);
        Task<RoomType> CreateRoomTypeAsync(RoomType roomType);
        Task<bool> UpdateRoomTypeAsync(RoomType roomType);
        Task<bool> DeleteRoomTypeAsync(int id);

        // Rooms
        Task<IEnumerable<Room>> GetAllRoomsAsync();
        Task<IEnumerable<Room>> GetAvailableRoomsAsync();
        Task<IEnumerable<Room>> GetRoomsByTypeAsync(int roomTypeId);
        Task<IEnumerable<Room>> GetRoomsByFloorAsync(int floor);
        Task<Room?> GetRoomByIdAsync(int id);
        Task<Room?> GetRoomByNumberAsync(string roomNumber);
        Task<Room> CreateRoomAsync(Room room);
        Task<bool> UpdateRoomAsync(Room room);
        Task<bool> DeleteRoomAsync(int id);
        Task<bool> UpdateRoomStatusAsync(int roomId, RoomStatus status);

        // Search & Filter
        Task<IEnumerable<RoomType>> SearchAvailableRoomTypesAsync(DateTime checkIn, DateTime checkOut, int? capacity = null);
    }
}
