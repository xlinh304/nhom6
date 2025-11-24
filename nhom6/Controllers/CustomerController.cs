using Microsoft.AspNetCore.Mvc;
using nhom6.Models;
using nhom6.Repositories1;
using nhom6.Services;
namespace nhom6.Controllers
{
    public class CustomerController : BaseController
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        // GET: /Customer
        public async Task<IActionResult> Index(string? search)
        {
            var customers = await _customerRepository.GetAllAsync();

            if (!string.IsNullOrEmpty(search))
            {
                customers = customers.Where(c =>
                    c.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.Phone.Contains(search) ||
                    (c.Email != null && c.Email.Contains(search))
                );
            }

            ViewBag.Search = search;
            return View(customers.OrderByDescending(c => c.CreatedAt).ToList());
        }

        // GET: /Customer/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                ShowErrorMessage("Không tìm thấy khách hàng");
                return RedirectToAction(nameof(Index));
            }

            return View(customer);
        }

        // GET: /Customer/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Customer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.CreatedAt = DateTime.Now;
            await _customerRepository.AddAsync(model);
            await _customerRepository.SaveChangesAsync();

            ShowSuccessMessage("Đã thêm khách hàng mới thành công!");
            return RedirectToAction(nameof(Index));
        }

        // GET: /Customer/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                ShowErrorMessage("Không tìm thấy khách hàng");
                return RedirectToAction(nameof(Index));
            }

            return View(customer);
        }

        // POST: /Customer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer model)
        {
            if (id != model.CustomerId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var existing = await _customerRepository.GetByIdAsync(id);
            if (existing == null)
            {
                ShowErrorMessage("Không tìm thấy khách hàng");
                return RedirectToAction(nameof(Index));
            }

            existing.FullName = model.FullName;
            existing.Phone = model.Phone;
            existing.Email = model.Email;
            existing.Address = model.Address;
            existing.IdentityCard = model.IdentityCard;
            existing.DateOfBirth = model.DateOfBirth;
            existing.Gender = model.Gender;
            existing.Nationality = model.Nationality;
            existing.Notes = model.Notes;
            // ĐÃ XÓA: existing.UpdatedAt = DateTime.Now;

            _customerRepository.Update(existing);
            await _customerRepository.SaveChangesAsync();

            ShowSuccessMessage("Cập nhật thông tin khách hàng thành công!");
            return RedirectToAction(nameof(Index));
        }

        // POST: /Customer/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                ShowErrorMessage("Không tìm thấy khách hàng");
                return RedirectToAction(nameof(Index));
            }

            _customerRepository.Delete(customer);
            await _customerRepository.SaveChangesAsync();

            ShowSuccessMessage("Đã xóa khách hàng thành công!");
            return RedirectToAction(nameof(Index));
        }
    }
}
