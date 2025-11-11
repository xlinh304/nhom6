using Microsoft.EntityFrameworkCore;
using nhom6.Data;
using nhom6.Models;

namespace nhom6.Repositories1
{
    public class RoomRepository : Repository<Room>, IRoomRepository
    {
        public RoomRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync()
        {
            return await _dbSet
                .Where(r => r.Status == RoomStatus.Available)
                .Include(r => r.RoomType)
                .OrderBy(r => r.FloorNumber)
                .ThenBy(r => r.RoomNumber)
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetRoomsByTypeAsync(int roomTypeId)
        {
            return await _dbSet
                .Where(r => r.RoomTypeId == roomTypeId)
                .Include(r => r.RoomType)
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetRoomsByFloorAsync(int floor)
        {
            return await _dbSet
                .Where(r => r.FloorNumber == floor)
                .Include(r => r.RoomType)
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsByTypeAsync(int roomTypeId, DateTime checkIn, DateTime checkOut)
        {
            return await _dbSet
                .Where(r => r.RoomTypeId == roomTypeId && r.Status == RoomStatus.Available)
                .Where(r => !r.Bookings.Any(b =>
                    b.Status != BookingStatus.Cancelled &&
                    b.CheckInDate < checkOut &&
                    b.CheckOutDate > checkIn
                ))
                .Include(r => r.RoomType)
                .ToListAsync();
        }

        public async Task<Room?> GetByRoomNumberAsync(string roomNumber)
        {
            return await _dbSet
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.RoomNumber == roomNumber);
        }

        public async Task<Room?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(r => r.RoomType)
                    .ThenInclude(rt => rt.RoomImages)
                .Include(r => r.Bookings.Where(b => b.Status != BookingStatus.Cancelled))
                .FirstOrDefaultAsync(r => r.RoomId == id);
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
        {
            var room = await _dbSet
                .Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.RoomId == roomId);

            if (room == null || room.Status != RoomStatus.Available)
                return false;

            var conflictingBookings = room.Bookings
                .Where(b => b.Status != BookingStatus.Cancelled)
                .Where(b => excludeBookingId == null || b.BookingId != excludeBookingId)
                .Where(b => b.CheckInDate < checkOut && b.CheckOutDate > checkIn);

            return !conflictingBookings.Any();
        }
    }
}
