using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using nhom6.Models;
using nhom6.Repositories1;

namespace nhom6.Controllers
{
    public class PaymentController : BaseController
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(
            IPaymentRepository paymentRepository,
            IBookingRepository bookingRepository,
            ILogger<PaymentController> logger)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
            _logger = logger;
        }

        // ========================================
        // GET: /Payment
        // ========================================
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, PaymentStatus? status)
        {
            try
            {
                IEnumerable<Payment> payments;

                // Mặc định lấy 30 ngày gần nhất
                var fromDate = startDate ?? DateTime.Today.AddDays(-30);
                var toDate = endDate ?? DateTime.Today;

                payments = await _paymentRepository.GetByDateRangeAsync(fromDate, toDate);

                // Lọc theo trạng thái
                if (status.HasValue)
                {
                    payments = payments.Where(p => p.Status == status.Value);
                }

                // Tính tổng
                ViewBag.TotalAmount = payments.Where(p => p.Status == PaymentStatus.Completed).Sum(p => p.Amount);
                ViewBag.TotalCount = payments.Count();
                ViewBag.StartDate = fromDate;
                ViewBag.EndDate = toDate;
                ViewBag.SelectedStatus = status;

                return View(payments.OrderByDescending(p => p.PaymentDate));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading payments");
                ShowErrorMessage("Không thể tải danh sách thanh toán");
                return View(new List<Payment>());
            }
        }

        // ========================================
        // GET: /Payment/Details/5
        // ========================================
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var payment = await _paymentRepository.GetByIdAsync(id);

                if (payment == null)
                {
                    ShowErrorMessage("Không tìm thấy thanh toán");
                    return RedirectToAction(nameof(Index));
                }

                // Load booking info
                var booking = await _bookingRepository.GetByIdWithDetailsAsync(payment.BookingId);
                ViewBag.Booking = booking;

                return View(payment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading payment details: {id}");
                ShowErrorMessage("Không thể tải thông tin thanh toán");
                return RedirectToAction(nameof(Index));
            }
        }

        // ========================================
        // GET: /Payment/Create
        // ========================================
        public async Task<IActionResult> Create(int? bookingId)
        {
            try
            {
                await LoadDropdownData();

                var payment = new Payment
                {
                    PaymentDate = DateTime.Now,
                    Status = PaymentStatus.Completed,
                    PaymentType = PaymentType.FullPayment,
                    PaymentMethod = PaymentMethod.Cash
                };

                // Nếu có bookingId, load thông tin booking
                if (bookingId.HasValue)
                {
                    var booking = await _bookingRepository.GetByIdWithDetailsAsync(bookingId.Value);
                    if (booking != null)
                    {
                        payment.BookingId = booking.BookingId;

                        // Tính số tiền còn lại phải trả
                        var totalPaid = await _paymentRepository.GetTotalPaidByBookingIdAsync(bookingId.Value);
                        var remaining = booking.TotalPrice - totalPaid;

                        ViewBag.Booking = booking;
                        ViewBag.TotalPaid = totalPaid;
                        ViewBag.RemainingAmount = remaining;
                        payment.Amount = remaining > 0 ? remaining : 0;
                    }
                }

                return View(payment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create payment form");
                ShowErrorMessage("Không thể tải form thanh toán");
                return RedirectToAction(nameof(Index));
            }
        }

        // ========================================
        // POST: /Payment/Create
        // ========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payment payment)
        {
            // ✅ KIỂM TRA VALIDATION TRƯỚC
            if (!ModelState.IsValid)
            {
                // Log các lỗi validation
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new {
                        Field = x.Key,
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage).ToList()
                    })
                    .ToList();

                foreach (var error in errors)
                {
                    _logger.LogWarning($"Validation Error - Field: {error.Field}, Errors: {string.Join(", ", error.Errors)}");
                }

                ShowErrorMessage("Dữ liệu không hợp lệ. Vui lòng kiểm tra lại các trường bắt buộc.");

                // Load lại dropdown và booking info
                await LoadDropdownData();

                if (payment.BookingId > 0)
                {
                    var bookingForView = await _bookingRepository.GetByIdWithDetailsAsync(payment.BookingId);
                    if (bookingForView != null)
                    {
                        var totalPaid = await _paymentRepository.GetTotalPaidByBookingIdAsync(payment.BookingId);
                        var remaining = bookingForView.TotalPrice - totalPaid;

                        ViewBag.Booking = bookingForView;
                        ViewBag.TotalPaid = totalPaid;
                        ViewBag.RemainingAmount = remaining;
                    }
                }

                return View(payment);
            }

            // ✅ NẾU VALIDATION HỢP LỆ, XỬ LÝ THANH TOÁN
            try
            {
                // Kiểm tra booking tồn tại
                var booking = await _bookingRepository.GetByIdAsync(payment.BookingId);
                if (booking == null)
                {
                    ShowErrorMessage("Không tìm thấy đặt phòng");
                    await LoadDropdownData();
                    return View(payment);
                }

                // Set thông tin thanh toán
                payment.PaymentDate = DateTime.Now;
                payment.ReceivedByUserId = CurrentUserId;

                // Nếu là đặt cọc và đã hoàn thành, cập nhật booking
                if (payment.PaymentType == PaymentType.Deposit && payment.Status == PaymentStatus.Completed)
                {
                    booking.DepositAmount += payment.Amount;
                    if (booking.Status == BookingStatus.Confirmed)
                    {
                        booking.Status = BookingStatus.Deposited;
                    }
                    _bookingRepository.Update(booking);
                }

                // Thêm payment vào database
                await _paymentRepository.AddAsync(payment);
                await _paymentRepository.SaveChangesAsync();

                _logger.LogInformation($"Payment created successfully: PaymentId={payment.PaymentId}, Amount={payment.Amount}, BookingId={payment.BookingId}");

                ShowSuccessMessage($"Đã thêm thanh toán {payment.Amount:N0} VNĐ thành công");
                return RedirectToAction("Details", "Booking", new { id = payment.BookingId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment");
                ShowErrorMessage($"Không thể tạo thanh toán: {ex.Message}");

                await LoadDropdownData();

                // Load lại booking info để hiển thị
                if (payment.BookingId > 0)
                {
                    var bookingForView = await _bookingRepository.GetByIdWithDetailsAsync(payment.BookingId);
                    if (bookingForView != null)
                    {
                        var totalPaid = await _paymentRepository.GetTotalPaidByBookingIdAsync(payment.BookingId);
                        var remaining = bookingForView.TotalPrice - totalPaid;

                        ViewBag.Booking = bookingForView;
                        ViewBag.TotalPaid = totalPaid;
                        ViewBag.RemainingAmount = remaining;
                    }
                }

                return View(payment);
            }
        }

        // ========================================
        // POST: /Payment/UpdateStatus
        // ========================================
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, PaymentStatus status)
        {
            try
            {
                var payment = await _paymentRepository.GetByIdAsync(id);

                if (payment == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy thanh toán" });
                }

                payment.Status = status;
                _paymentRepository.Update(payment);
                await _paymentRepository.SaveChangesAsync();

                return Json(new { success = true, message = "Đã cập nhật trạng thái" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating payment status: {id}");
                return Json(new { success = false, message = "Không thể cập nhật" });
            }
        }

        // ========================================
        // POST: /Payment/Delete/5
        // ========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (!IsAdmin)
                {
                    return Json(new { success = false, message = "Chỉ Admin mới có quyền xóa" });
                }

                var payment = await _paymentRepository.GetByIdAsync(id);

                if (payment == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy thanh toán" });
                }

                _paymentRepository.Delete(payment);
                await _paymentRepository.SaveChangesAsync();

                return Json(new { success = true, message = "Đã xóa thanh toán" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting payment: {id}");
                return Json(new { success = false, message = "Không thể xóa thanh toán" });
            }
        }

        // ========================================
        // GET: /Payment/ByBooking/5
        // ========================================
        public async Task<IActionResult> ByBooking(int bookingId)
        {
            try
            {
                var payments = await _paymentRepository.GetByBookingIdAsync(bookingId);
                var booking = await _bookingRepository.GetByIdWithDetailsAsync(bookingId);

                if (booking == null)
                {
                    ShowErrorMessage("Không tìm thấy đặt phòng");
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.Booking = booking;
                ViewBag.TotalPaid = await _paymentRepository.GetTotalPaidByBookingIdAsync(bookingId);

                return View(payments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading payments for booking: {bookingId}");
                ShowErrorMessage("Không thể tải danh sách thanh toán");
                return RedirectToAction(nameof(Index));
            }
        }

        // ========================================
        // HELPER
        // ========================================
        private async Task LoadDropdownData()
        {
            // Load danh sách booking chưa thanh toán đủ
            var bookings = await _bookingRepository.GetAllAsync();
            var activeBookings = bookings
                .Where(b => b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.CheckedOut)
                .OrderByDescending(b => b.BookingDate)
                .Select(b => new
                {
                    b.BookingId,
                    DisplayText = $"#{b.BookingId} - {b.Customer?.FullName} - Phòng {b.Room?.RoomNumber}"
                });

            ViewBag.Bookings = new SelectList(activeBookings, "BookingId", "DisplayText");
        }
    }
}