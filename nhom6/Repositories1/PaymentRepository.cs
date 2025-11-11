using nhom6.Data;
using nhom6.Models;
using Microsoft.EntityFrameworkCore;

namespace nhom6.Repositories1
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Payment>> GetByBookingIdAsync(int bookingId)
        {
            return await _dbSet
                .Where(p => p.BookingId == bookingId)
                .Include(p => p.ReceivedByUser)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalPaidByBookingIdAsync(int bookingId)
        {
            return await _dbSet
                .Where(p => p.BookingId == bookingId && p.Status == PaymentStatus.Completed)
                .SumAsync(p => p.Amount);
        }

        public async Task<IEnumerable<Payment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                .Include(p => p.Booking)
                    .ThenInclude(b => b.Customer)
                .Include(p => p.ReceivedByUser)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalRevenueByDateAsync(DateTime date)
        {
            return await _dbSet
                .Where(p => p.PaymentDate.Date == date.Date && p.Status == PaymentStatus.Completed)
                .SumAsync(p => p.Amount);
        }
    }
}
