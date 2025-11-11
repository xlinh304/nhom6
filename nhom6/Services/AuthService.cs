using nhom6.Models;
using nhom6.Repositories1;
using System.Security.Cryptography;
using System.Text;

namespace nhom6.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 30;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            // Tìm user
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null)
                return null;

            // Kiểm tra tài khoản có bị khóa không
            if (IsAccountLocked(user))
                return null;

            // Kiểm tra tài khoản có active không
            if (!user.IsActive)
                return null;

            // Kiểm tra mật khẩu
            if (!VerifyPassword(password, user.PasswordHash))
            {
                // Tăng số lần đăng nhập sai
                await _userRepository.IncrementFailedLoginAsync(user.UserId);

                // Nếu quá số lần cho phép, khóa tài khoản
                user = await _userRepository.GetByIdAsync(user.UserId);
                if (user!.FailedLoginAttempts >= MaxFailedAttempts)
                {
                    var lockUntil = DateTime.Now.AddMinutes(LockoutMinutes);
                    await _userRepository.LockAccountAsync(user.UserId, lockUntil);
                }

                return null;
            }

            // Đăng nhập thành công
            await _userRepository.ResetFailedLoginAsync(user.UserId);
            await _userRepository.UpdateLastLoginAsync(user.UserId);

            return await _userRepository.GetByIdAsync(user.UserId);
        }

        public async Task<User> RegisterAsync(User user, string password)
        {
            // Kiểm tra username đã tồn tại
            if (await _userRepository.UsernameExistsAsync(user.Username))
                throw new InvalidOperationException("Username đã tồn tại");

            // Kiểm tra email đã tồn tại
            if (await _userRepository.EmailExistsAsync(user.Email))
                throw new InvalidOperationException("Email đã tồn tại");

            // Hash password
            user.PasswordHash = HashPassword(password);
            user.CreatedAt = DateTime.Now;
            user.IsActive = true;

            // Lưu vào database
            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return user;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return false;

            // Kiểm tra mật khẩu cũ
            if (!VerifyPassword(oldPassword, user.PasswordHash))
                return false;

            // Cập nhật mật khẩu mới
            user.PasswordHash = HashPassword(newPassword);
            user.UpdatedAt = DateTime.Now;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ResetPasswordAsync(int userId, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return false;

            user.PasswordHash = HashPassword(newPassword);
            user.UpdatedAt = DateTime.Now;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            return true;
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            var hash = HashPassword(password);
            return hash.Equals(passwordHash, StringComparison.OrdinalIgnoreCase);
        }

        public string HashPassword(string password)
        {
            // Sử dụng MD5 (đơn giản cho demo)
            // Trong production nên dùng BCrypt hoặc ASP.NET Identity
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(password);
            var hashBytes = md5.ComputeHash(inputBytes);
            return Convert.ToHexString(hashBytes).ToLower();
        }

        public bool IsAccountLocked(User user)
        {
            if (user.LockedUntil == null)
                return false;

            if (user.LockedUntil > DateTime.Now)
                return true;

            // Hết thời gian khóa, tự động mở khóa
            return false;
        }
    }
}
