using Microsoft.EntityFrameworkCore;
using nhom6.Data;
using nhom6.Models;

namespace nhom6.Repositories1
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        public BookingRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Booking?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(b => b.Customer)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .Include(b => b.Payments)
                .Include(b => b.CreatedByUser)
                .Include(b => b.Review)
                .FirstOrDefaultAsync(b => b.BookingId == id);
        }

        public async Task<IEnumerable<Booking>> GetByCustomerIdAsync(int customerId)
        {
            return await _dbSet
                .Where(b => b.CustomerId == customerId)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .Include(b => b.Payments)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByRoomIdAsync(int roomId)
        {
            return await _dbSet
                .Where(b => b.RoomId == roomId)
                .Include(b => b.Customer)
                .Include(b => b.Payments)
                .OrderByDescending(b => b.CheckInDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByStatusAsync(BookingStatus status)
        {
            return await _dbSet
                .Where(b => b.Status == status)
                .Include(b => b.Customer)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .OrderBy(b => b.CheckInDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(b => b.CheckInDate <= endDate && b.CheckOutDate >= startDate)
                .Include(b => b.Customer)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .OrderBy(b => b.CheckInDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetTodayCheckInsAsync()
        {
            var today = DateTime.Today;
            return await _dbSet
                .Where(b => b.CheckInDate.Date == today && b.Status == BookingStatus.Confirmed)
                .Include(b => b.Customer)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetTodayCheckOutsAsync()
        {
            var today = DateTime.Today;
            return await _dbSet
                .Where(b => b.CheckOutDate.Date == today && b.Status == BookingStatus.CheckedIn)
                .Include(b => b.Customer)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetUpcomingBookingsAsync(int days = 7)
        {
            var startDate = DateTime.Today;
            var endDate = startDate.AddDays(days);

            return await _dbSet
                .Where(b => b.CheckInDate >= startDate && b.CheckInDate <= endDate)
                .Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Deposited)
                .Include(b => b.Customer)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .OrderBy(b => b.CheckInDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(b => b.CheckOutDate >= startDate && b.CheckOutDate <= endDate)
                .Where(b => b.Status == BookingStatus.CheckedOut)
                .SumAsync(b => b.TotalPrice);
        }

        public async Task<int> GetBookingCountByStatusAsync(BookingStatus status)
        {
            return await _dbSet
                .CountAsync(b => b.Status == status);
        }
        public async Task<IEnumerable<Booking>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(b => b.Customer)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }
    }

}
