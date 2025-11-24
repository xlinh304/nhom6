using nhom6.Models;

namespace nhom6.Repositories1
{
    public interface IUserRepository : IRepository<User>
    {
        /// <summary>
        /// Lấy user theo username
        /// </summary>
        Task<User?> GetByUsernameAsync(string username);

        /// <summary>
        /// Lấy user theo email
        /// </summary>
        Task<User?> GetByEmailAsync(string email);

        /// <summary>
        /// Kiểm tra username đã tồn tại chưa
        /// </summary>
        Task<bool> UsernameExistsAsync(string username);

        /// <summary>
        /// Kiểm tra email đã tồn tại chưa
        /// </summary>
        Task<bool> EmailExistsAsync(string email);

        /// <summary>
        /// Lấy users theo role
        /// </summary>
        Task<IEnumerable<User>> GetByRoleAsync(UserRole role);

        /// <summary>
        /// Lấy users đang hoạt động
        /// </summary>
        Task<IEnumerable<User>> GetActiveUsersAsync();

        /// <summary>
        /// Cập nhật lần đăng nhập cuối
        /// </summary>
        Task UpdateLastLoginAsync(int userId);

        /// <summary>
        /// Tăng số lần đăng nhập sai
        /// </summary>
        Task IncrementFailedLoginAsync(int userId);

        /// <summary>
        /// Reset số lần đăng nhập sai
        /// </summary>
        Task ResetFailedLoginAsync(int userId);

        /// <summary>
        /// Khóa tài khoản
        /// </summary>
        Task LockAccountAsync(int userId, DateTime lockUntil);
        Task DeleteAsync(int Id);
    }
}
