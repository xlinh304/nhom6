using Microsoft.AspNetCore.Mvc;
using nhom6.Models;
using nhom6.Services;
using nhom6.Repositories1;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace nhom6.Controllers
{
    /// <summary>
    /// BookingController - Quản lý đặt phòng cho Admin/Staff
    /// </summary>
    public class BookingController : BaseController
    {
        private readonly IBookingService _bookingService;
        private readonly IBookingRepository _bookingRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<BookingController> _logger;

        public BookingController(
            IBookingService bookingService,
            IBookingRepository bookingRepository,
            IRoomRepository roomRepository,
            ICustomerRepository customerRepository,
            ILogger<BookingController> logger)
        {
            _bookingService = bookingService;
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
            _customerRepository = customerRepository;
            _logger = logger;
        }

        // ========================================
        // GET: /Booking
        public async Task<IActionResult> Index(BookingStatus? status, DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<Booking> bookings;

                // Lọc theo điều kiện
                if (status.HasValue)
                {
                    bookings = await _bookingRepository.GetByStatusAsync(status.Value);
                    ViewBag.SelectedStatus = status.Value;
                }
                else if (startDate.HasValue && endDate.HasValue)
                {
                    bookings = await _bookingRepository.GetByDateRangeAsync(startDate.Value, endDate.Value);
                    ViewBag.StartDate = startDate.Value;
                    ViewBag.EndDate = endDate.Value;
                }
                else
                {
                    // SỬA: Dùng GetAllWithDetailsAsync thay vì GetAllAsync
                    bookings = await _bookingRepository.GetAllWithDetailsAsync();
                }

                // Sắp xếp: mới nhất trước
                bookings = bookings.OrderByDescending(b => b.BookingDate);

                return View(bookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading bookings");
                ShowErrorMessage("Không thể tải danh sách đặt phòng");
                return View(new List<Booking>());
            }
        }

        // ========================================
        // GET: /Booking/Details/5
        // ========================================
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var booking = await _bookingRepository.GetByIdWithDetailsAsync(id);

                if (booking == null)
                {
                    ShowErrorMessage("Không tìm thấy đặt phòng");
                    return RedirectToAction(nameof(Index));
                }

                return View(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading booking details: {id}");
                ShowErrorMessage("Không thể tải thông tin đặt phòng");
                return RedirectToAction(nameof(Index));
            }
        }

        // ========================================
        // GET: /Booking/Create
        // ========================================
        public async Task<IActionResult> Create()
        {
            try
            {
                await LoadDropdownData();
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create booking form");
                ShowErrorMessage("Không thể tải form đặt phòng");
                return RedirectToAction(nameof(Index));
            }
        }

        // ========================================
        // POST: /Booking/Create
        // ========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownData();
                return View(booking);
            }

            try
            {
                // Validate dates
                if (booking.CheckOutDate <= booking.CheckInDate)
                {
                    ShowErrorMessage("Ngày trả phòng phải sau ngày nhận phòng");
                    await LoadDropdownData();
                    return View(booking);
                }

                // Kiểm tra phòng trống
                var isAvailable = await _bookingService.IsRoomAvailableAsync(
                    booking.RoomId,
                    booking.CheckInDate,
                    booking.CheckOutDate
                );

                if (!isAvailable)
                {
                    ShowErrorMessage("Phòng không còn trống trong khoảng thời gian này");
                    await LoadDropdownData();
                    return View(booking);
                }

                // Set thông tin mặc định
                booking.BookingDate = DateTime.Now;
                booking.CreatedAt = DateTime.Now;
                booking.CreatedByUserId = CurrentUserId;
                booking.Status = BookingStatus.Confirmed; // Admin tạo thì confirm luôn

                // Tạo booking
                await _bookingService.CreateBookingAsync(booking);

                ShowSuccessMessage($"Đã tạo đặt phòng #{booking.BookingId} thành công");
                return RedirectToAction(nameof(Details), new { id = booking.BookingId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating booking");
                ShowErrorMessage($"Không thể tạo đặt phòng: {ex.Message}");
                await LoadDropdownData();
                return View(booking);
            }
        }

        // ========================================
        // GET: /Booking/Edit/5
        // ========================================
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var booking = await _bookingRepository.GetByIdWithDetailsAsync(id);

                if (booking == null)
                {
                    ShowErrorMessage("Không tìm thấy đặt phòng");
                    return RedirectToAction(nameof(Index));
                }

                // Không cho sửa booking đã check-out hoặc đã hủy
                if (booking.Status == BookingStatus.CheckedOut || booking.Status == BookingStatus.Cancelled)
                {
                    ShowErrorMessage("Không thể sửa đặt phòng đã hoàn thành hoặc đã hủy");
                    return RedirectToAction(nameof(Details), new { id });
                }

                await LoadDropdownData();
                return View(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading booking for edit: {id}");
                ShowErrorMessage("Không thể tải thông tin đặt phòng");
                return RedirectToAction(nameof(Index));
            }
        }

        // ========================================
        // POST: /Booking/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.BookingId)
            {
                ShowErrorMessage("Dữ liệu không hợp lệ");
                return RedirectToAction(nameof(Index));
            }

            // Bỏ qua validation cho navigation properties (QUAN TRỌNG!)
            ModelState.Remove("Customer");
            ModelState.Remove("Room");
            ModelState.Remove("Room.RoomType");
            ModelState.Remove("Room.RoomNumber");
            ModelState.Remove("CreatedByUser");
            ModelState.Remove("Payments");
            ModelState.Remove("Review");

            if (!ModelState.IsValid)
            {
                // Log lỗi validation để debug
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key].Errors;
                    foreach (var error in errors)
                    {
                        _logger.LogWarning($"Validation error [{key}]: {error.ErrorMessage}");
                    }
                }

                await LoadDropdownData();

                // Load lại Customer để hiển thị trong View
                var bookingWithCustomer = await _bookingRepository.GetByIdWithDetailsAsync(id);
                if (bookingWithCustomer != null)
                {
                    booking.Customer = bookingWithCustomer.Customer;
                    booking.Room = bookingWithCustomer.Room;
                }

                return View(booking);
            }

            try
            {
                // Validate dates
                if (booking.CheckOutDate <= booking.CheckInDate)
                {
                    ShowErrorMessage("Ngày trả phòng phải sau ngày nhận phòng");
                    await LoadDropdownData();

                    var temp = await _bookingRepository.GetByIdWithDetailsAsync(id);
                    if (temp != null)
                    {
                        booking.Customer = temp.Customer;
                        booking.Room = temp.Room;
                    }
                    return View(booking);
                }

                // Lấy booking hiện tại từ database
                var existingBooking = await _bookingRepository.GetByIdAsync(id);
                if (existingBooking == null)
                {
                    ShowErrorMessage("Không tìm thấy đặt phòng");
                    return RedirectToAction(nameof(Index));
                }

                // Kiểm tra nếu thay đổi phòng hoặc ngày
                bool roomOrDateChanged =
                    existingBooking.RoomId != booking.RoomId ||
                    existingBooking.CheckInDate.Date != booking.CheckInDate.Date ||
                    existingBooking.CheckOutDate.Date != booking.CheckOutDate.Date;

                if (roomOrDateChanged)
                {
                    // Kiểm tra phòng trống (loại trừ booking hiện tại)
                    var isAvailable = await _bookingService.IsRoomAvailableAsync(
                        booking.RoomId,
                        booking.CheckInDate,
                        booking.CheckOutDate,
                        booking.BookingId
                    );

                    if (!isAvailable)
                    {
                        ShowErrorMessage("Phòng không còn trống trong khoảng thời gian này");
                        await LoadDropdownData();

                        var temp2 = await _bookingRepository.GetByIdWithDetailsAsync(id);
                        if (temp2 != null)
                        {
                            booking.Customer = temp2.Customer;
                            booking.Room = temp2.Room;
                        }
                        return View(booking);
                    }
                }

                // CẬP NHẬT TRỰC TIẾP CÁC TRƯỜNG (không dùng UpdateBookingAsync)
                existingBooking.RoomId = booking.RoomId;
                existingBooking.CheckInDate = booking.CheckInDate;
                existingBooking.CheckOutDate = booking.CheckOutDate;
                existingBooking.NumberOfGuests = booking.NumberOfGuests;
                existingBooking.Status = booking.Status;
                existingBooking.TotalPrice = booking.TotalPrice;
                existingBooking.DepositAmount = booking.DepositAmount;
                existingBooking.SpecialRequests = booking.SpecialRequests;
                existingBooking.UpdatedAt = DateTime.Now;

                // Lưu thay đổi
                _bookingRepository.Update(existingBooking);
                await _bookingRepository.SaveChangesAsync();

                ShowSuccessMessage($"Đã cập nhật đặt phòng #{booking.BookingId} thành công");
                return RedirectToAction(nameof(Details), new { id = booking.BookingId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating booking: {id}");
                ShowErrorMessage($"Lỗi: {ex.Message}");

                await LoadDropdownData();

                var temp3 = await _bookingRepository.GetByIdWithDetailsAsync(id);
                if (temp3 != null)
                {
                    booking.Customer = temp3.Customer;
                    booking.Room = temp3.Room;
                }
                return View(booking);
            }
        }

        // ========================================
        // POST: /Booking/Delete/5
        // ========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var booking = await _bookingRepository.GetByIdAsync(id);

                if (booking == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đặt phòng" });
                }

                // Chỉ Admin mới được xóa
                if (!IsAdmin)
                {
                    return Json(new { success = false, message = "Chỉ Admin mới có quyền xóa đặt phòng" });
                }

                // Không xóa booking đã check-in hoặc check-out
                if (booking.Status == BookingStatus.CheckedIn || booking.Status == BookingStatus.CheckedOut)
                {
                    return Json(new { success = false, message = "Không thể xóa đặt phòng đã check-in hoặc check-out" });
                }

                _bookingRepository.Delete(booking);
                await _bookingRepository.SaveChangesAsync();

                return Json(new { success = true, message = "Đã xóa đặt phòng thành công" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting booking: {id}");
                return Json(new { success = false, message = "Không thể xóa đặt phòng" });
            }
        }

        // ========================================
        // POST: /Booking/Cancel/5
        // ========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, string reason)
        {
            try
            {
                var result = await _bookingService.CancelBookingAsync(id, reason);

                if (result)
                {
                    ShowSuccessMessage($"Đã hủy đặt phòng #{id}");
                    return RedirectToAction(nameof(Details), new { id });
                }
                else
                {
                    ShowErrorMessage("Không thể hủy đặt phòng");
                    return RedirectToAction(nameof(Details), new { id });
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowErrorMessage(ex.Message);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error cancelling booking: {id}");
                ShowErrorMessage("Đã xảy ra lỗi khi hủy đặt phòng");
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        // ========================================
        // POST: /Booking/CheckIn/5
        // ========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int id)
        {
            try
            {
                var result = await _bookingService.CheckInAsync(id);

                if (result)
                {
                    ShowSuccessMessage($"Đã check-in thành công cho booking #{id}");
                    return RedirectToAction(nameof(Details), new { id });
                }
                else
                {
                    ShowErrorMessage("Không thể check-in");
                    return RedirectToAction(nameof(Details), new { id });
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowErrorMessage(ex.Message);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking in booking: {id}");
                ShowErrorMessage("Đã xảy ra lỗi khi check-in");
                return RedirectToAction(nameof(Details), new { id });
            }
        }
        // POST: /Booking/Confirm/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            try
            {
                var booking = await _bookingRepository.GetByIdAsync(id);

                if (booking == null)
                {
                    ShowErrorMessage("Không tìm thấy đặt phòng");
                    return RedirectToAction(nameof(Index));
                }

                // Chỉ xác nhận được booking đang Pending
                if (booking.Status != BookingStatus.Pending)
                {
                    ShowErrorMessage("Chỉ có thể xác nhận đặt phòng đang chờ xác nhận");
                    return RedirectToAction(nameof(Details), new { id });
                }

                booking.Status = BookingStatus.Confirmed;
                booking.UpdatedAt = DateTime.Now;

                _bookingRepository.Update(booking);
                await _bookingRepository.SaveChangesAsync();

                ShowSuccessMessage($"Đã xác nhận đặt phòng #{id} thành công");
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error confirming booking: {id}");
                ShowErrorMessage("Đã xảy ra lỗi khi xác nhận đặt phòng");
                return RedirectToAction(nameof(Details), new { id });
            }
        }
        // ========================================
        // POST: /Booking/CheckOut/5
        // ========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOut(int id)
        {
            try
            {
                var result = await _bookingService.CheckOutAsync(id);

                if (result)
                {
                    ShowSuccessMessage($"Đã check-out thành công cho booking #{id}");
                    return RedirectToAction(nameof(Details), new { id });
                }
                else
                {
                    ShowErrorMessage("Không thể check-out");
                    return RedirectToAction(nameof(Details), new { id });
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowErrorMessage(ex.Message);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking out booking: {id}");
                ShowErrorMessage("Đã xảy ra lỗi khi check-out");
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        // ========================================
        // POST: /Booking/UpdateStatus
        // ========================================
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, BookingStatus status)
        {
            try
            {
                var booking = await _bookingRepository.GetByIdAsync(id);

                if (booking == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đặt phòng" });
                }

                booking.Status = status;
                booking.UpdatedAt = DateTime.Now;

                _bookingRepository.Update(booking);
                await _bookingRepository.SaveChangesAsync();

                return Json(new { success = true, message = "Đã cập nhật trạng thái" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating booking status: {id}");
                return Json(new { success = false, message = "Không thể cập nhật trạng thái" });
            }
        }

        // ========================================
        // HELPER METHODS
        // ========================================

        private async Task LoadDropdownData()
        {
            // Load danh sách khách hàng
            var customers = await _customerRepository.GetAllAsync();
            ViewBag.Customers = new SelectList(
                customers.OrderBy(c => c.FullName),
                "CustomerId",
                "FullName"
            );

            // Load TẤT CẢ phòng (bao gồm cả phòng đang sử dụng để Edit đúng)
            var rooms = await _roomRepository.GetAllAsync();
            ViewBag.Rooms = new SelectList(
                rooms.OrderBy(r => r.RoomNumber),
                "RoomId",
                "RoomNumber"
            );

            // Load enum BookingStatus
            ViewBag.BookingStatuses = new SelectList(
                Enum.GetValues(typeof(BookingStatus))
            );
        }
    }
}