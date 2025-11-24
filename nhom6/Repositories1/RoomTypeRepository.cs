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

        // ========== GET ACTIVE ROOM TYPES ==========
        public async Task<IEnumerable<RoomType>> GetActiveRoomTypesAsync()
        {
            return await _dbSet
                .Where(rt => rt.IsActive)
                .Include(rt => rt.RoomImages.OrderBy(i => i.DisplayOrder)) // ✅ Sắp xếp ảnh
                .Include(rt => rt.Rooms)
                .OrderBy(rt => rt.BasePrice)
                .ToListAsync();
        }

        // ========== GET BY ID WITH DETAILS (Include Images) ==========
        public async Task<RoomType?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(rt => rt.RoomImages.OrderBy(i => i.DisplayOrder)) // ✅ Sắp xếp ảnh
                .Include(rt => rt.Rooms)
                .Include(rt => rt.SeasonalPrices)
                .FirstOrDefaultAsync(rt => rt.RoomTypeId == id);
        }

        // ========== SEARCH AVAILABLE ROOM TYPES ==========
        public async Task<IEnumerable<RoomType>> GetAvailableRoomTypesAsync(DateTime checkIn, DateTime checkOut)
        {
            // Lấy các loại phòng có ít nhất 1 phòng available trong khoảng thời gian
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
                .Include(rt => rt.RoomImages.OrderBy(i => i.DisplayOrder)) // ✅ Sắp xếp ảnh
                .Include(rt => rt.Rooms)
                .OrderBy(rt => rt.BasePrice)
                .ToListAsync();
        }
    }
}