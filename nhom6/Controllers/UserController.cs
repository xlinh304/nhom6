using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using nhom6.Models;
using nhom6.Repositories1;
using System.Security.Cryptography;
using System.Text;

namespace nhom6.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // GET: User
        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllAsync();
            return View(users);
        }

        // GET: User/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userRepository.GetByIdAsync(id.Value);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: User/Create
        public IActionResult Create()
        {
            return View(new UserCreateViewModel());
        }

        // POST: User/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            if (await _userRepository.UsernameExistsAsync(model.Username))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
            }

            if (await _userRepository.EmailExistsAsync(model.Email))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại");
            }

            if (ModelState.IsValid)
            {
                var user = new User
                {
                    Username = model.Username,
                    FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    Role = model.Role,
                    IsActive = model.IsActive,
                    PasswordHash = HashPassword(model.Password),
                    CreatedAt = DateTime.Now
                };

                await _userRepository.AddAsync(user);
                await _userRepository.SaveChangesAsync();

                TempData["Success"] = "Tạo người dùng thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: User/Edit/5
        // GET: User/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userRepository.GetByIdAsync(id.Value);
            if (user == null)
            {
                return NotFound();
            }

            var model = new UserEditViewModel
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                IsActive = user.IsActive
            };

            return View(model);
        }

        // POST: User/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UserEditViewModel model)
        {
            if (id != model.UserId)
            {
                return NotFound();
            }

            var existingUser = await _userRepository.GetByIdAsync(id);
            if (existingUser == null)
            {
                return NotFound();
            }

            // Kiểm tra username trùng
            var userWithSameUsername = await _userRepository.GetByUsernameAsync(model.Username);
            if (userWithSameUsername != null && userWithSameUsername.UserId != id)
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
            }

            // Kiểm tra email trùng
            var userWithSameEmail = await _userRepository.GetByEmailAsync(model.Email);
            if (userWithSameEmail != null && userWithSameEmail.UserId != id)
            {
                ModelState.AddModelError("Email", "Email đã tồn tại");
            }

            if (ModelState.IsValid)
            {
                existingUser.Username = model.Username;
                existingUser.FullName = model.FullName;
                existingUser.Email = model.Email;
                existingUser.Phone = model.Phone;
                existingUser.Role = model.Role;
                existingUser.IsActive = model.IsActive;
                existingUser.UpdatedAt = DateTime.Now;

                // Cập nhật mật khẩu nếu có
                if (!string.IsNullOrWhiteSpace(model.NewPassword))
                {
                    existingUser.PasswordHash = HashPassword(model.NewPassword);
                }

                _userRepository.Update(existingUser);
                await _userRepository.SaveChangesAsync();

                TempData["Success"] = "Cập nhật người dùng thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: User/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userRepository.GetByIdAsync(id.Value);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: User/DeleteConfirmed
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user != null)
            {
                await _userRepository.DeleteAsync(userId);
                await _userRepository.SaveChangesAsync();
                TempData["Success"] = "Xóa người dùng thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        // Helper methods
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hash;
        }
    }
}
