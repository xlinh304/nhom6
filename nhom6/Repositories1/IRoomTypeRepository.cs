using nhom6.Models;

namespace nhom6.Repositories1
{
    public interface IRoomTypeRepository : IRepository<RoomType>
    {
        Task<IEnumerable<RoomType>> GetActiveRoomTypesAsync();
        Task<RoomType?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<RoomType>> GetAvailableRoomTypesAsync(DateTime checkIn, DateTime checkOut);
    }
}
