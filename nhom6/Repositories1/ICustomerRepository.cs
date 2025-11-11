using nhom6.Models;

namespace nhom6.Repositories1
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer?> GetByEmailAsync(string email);
        Task<Customer?> GetByPhoneAsync(string phone);
        Task<Customer?> GetByIdentityCardAsync(string identityCard);
        Task<Customer?> GetByIdWithBookingsAsync(int id);
        Task<IEnumerable<Customer>> SearchCustomersAsync(string searchTerm);
    }
}
