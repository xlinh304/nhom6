using nhom6.Models;

namespace nhom6.Repositories1
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<Booking?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Booking>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<Booking>> GetByRoomIdAsync(int roomId);
        Task<IEnumerable<Booking>> GetByStatusAsync(BookingStatus status);
        Task<IEnumerable<Booking>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<Booking>> GetTodayCheckInsAsync();
        Task<IEnumerable<Booking>> GetTodayCheckOutsAsync();
        Task<IEnumerable<Booking>> GetUpcomingBookingsAsync(int days = 7);
        Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate);
        Task<int> GetBookingCountByStatusAsync(BookingStatus status);
        Task<IEnumerable<Booking>> GetAllWithDetailsAsync();
    }
}
