using Microsoft.EntityFrameworkCore;
using nhom6.Data;
using nhom6.Models;

namespace nhom6.Repositories1
{
    public class RoomTypeRepository : Repository<RoomType>, IRoomTypeRepository
    {
        public RoomTypeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<RoomType>> GetActiveRoomTypesAsync()
        {
            return await _dbSet
                .Where(rt => rt.IsActive)
                .Include(rt => rt.RoomImages)
                .OrderBy(rt => rt.BasePrice)
                .ToListAsync();
        }

        public async Task<RoomType?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(rt => rt.RoomImages)
                .Include(rt => rt.Rooms)
                .Include(rt => rt.SeasonalPrices)
                .FirstOrDefaultAsync(rt => rt.RoomTypeId == id);
        }

        public async Task<IEnumerable<RoomType>> GetAvailableRoomTypesAsync(DateTime checkIn, DateTime checkOut)
        {
            // Lấy các loại phòng có ít nhất 1 phòng available
            return await _dbSet
                .Where(rt => rt.IsActive)
                .Where(rt => rt.Rooms.Any(r =>
                    r.Status == RoomStatus.Available &&
                    !r.Bookings.Any(b =>
                        b.Status != BookingStatus.Cancelled &&
                        b.CheckInDate < checkOut &&
                        b.CheckOutDate > checkIn
                    )
                ))
                .Include(rt => rt.RoomImages)
                .ToListAsync();
        }
    }
}
