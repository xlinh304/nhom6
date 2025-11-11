using Microsoft.EntityFrameworkCore;
using nhom6.Data;
using nhom6.Models;

namespace nhom6.Repositories1
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<Customer?> GetByPhoneAsync(string phone)
        {
            return await _dbSet
                .FirstOrDefaultAsync(c => c.Phone == phone);
        }

        public async Task<Customer?> GetByIdentityCardAsync(string identityCard)
        {
            return await _dbSet
                .FirstOrDefaultAsync(c => c.IdentityCard == identityCard);
        }

        public async Task<Customer?> GetByIdWithBookingsAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Bookings)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.RoomType)
                .Include(c => c.Reviews)
                .FirstOrDefaultAsync(c => c.CustomerId == id);
        }

        public async Task<IEnumerable<Customer>> SearchCustomersAsync(string searchTerm)
        {
            return await _dbSet
                .Where(c =>
                    c.FullName.Contains(searchTerm) ||
                    c.Email!.Contains(searchTerm) ||
                    c.Phone.Contains(searchTerm) ||
                    c.IdentityCard!.Contains(searchTerm))
                .OrderBy(c => c.FullName)
                .ToListAsync();
        }
    }
}
