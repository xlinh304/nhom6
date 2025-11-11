using nhom6.Models;

namespace nhom6.Repositories1
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetByBookingIdAsync(int bookingId);
        Task<decimal> GetTotalPaidByBookingIdAsync(int bookingId);
        Task<IEnumerable<Payment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<decimal> GetTotalRevenueByDateAsync(DateTime date);
    }
}
