using nhom6.Models;

namespace nhom6.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Đăng nhập
        /// </summary>
        Task<User?> LoginAsync(string username, string password);

        /// <summary>
        /// Đăng ký user mới
        /// </summary>
        Task<User> RegisterAsync(User user, string password);

        /// <summary>
        /// Thay đổi mật khẩu
        /// </summary>
        Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);

        /// <summary>
        /// Reset mật khẩu
        /// </summary>
        Task<bool> ResetPasswordAsync(int userId, string newPassword);

        /// <summary>
        /// Kiểm tra mật khẩu
        /// </summary>
        bool VerifyPassword(string password, string passwordHash);

        /// <summary>
        /// Hash mật khẩu
        /// </summary>
        string HashPassword(string password);

        /// <summary>
        /// Kiểm tra tài khoản có bị khóa không
        /// </summary>
        bool IsAccountLocked(User user);
    }
}
