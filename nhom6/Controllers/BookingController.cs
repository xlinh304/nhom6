// ================================================================
// FILE: Controllers/BookController.cs
// Controller xử lý đặt phòng cho khách hàng (không cần đăng nhập)
// ================================================================

using Microsoft.AspNetCore.Mvc;
using nhom6.Models;
using nhom6.Repositories1;
using nhom6.Services;
using nhom6.ViewModels;

namespace HotelBookingSystem.Controllers
{
    /// <summary>
    /// BookController - Xử lý đặt phòng
    /// KHÔNG kế thừa BaseController vì khách không cần đăng nhập
    /// </summary>
    public class BookController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<BookController> _logger;

        public BookController(
            IBookingService bookingService,
            IRoomService roomService,
            ICustomerRepository customerRepository,
            ILogger<BookController> logger)
        {
            _bookingService = bookingService;
            _roomService = roomService;
            _customerRepository = customerRepository;
            _logger = logger;
        }

        // GET: /Book/Create
        public async Task<IActionResult> Create(int roomTypeId, DateTime checkIn, DateTime checkOut, int guests = 2)
        {
            try
            {
                // Validate dates
                if (checkOut <= checkIn)
                {
                    TempData["ErrorMessage"] = "Ngày trả phòng phải sau ngày nhận phòng";
                    return RedirectToAction("Details", "Rooms", new { id = roomTypeId });
                }

                // Lấy thông tin loại phòng
                var roomType = await _roomService.GetRoomTypeByIdAsync(roomTypeId);
                if (roomType == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy loại phòng";
                    return RedirectToAction("Index", "Rooms");
                }

                // Lấy phòng trống
                var availableRooms = await _bookingService.GetAvailableRoomsAsync(roomTypeId, checkIn, checkOut);
                if (!availableRooms.Any())
                {
                    TempData["ErrorMessage"] = "Không còn phòng trống trong khoảng thời gian này";
                    return RedirectToAction("Details", "Rooms", new { id = roomTypeId });
                }

                // Tính tổng tiền
                var totalPrice = await _bookingService.CalculateTotalPriceAsync(roomTypeId, checkIn, checkOut);

                // Tạo ViewModel
                var model = new BookingCreateViewModel
                {
                    RoomId = availableRooms.First().RoomId,
                    CheckInDate = checkIn,
                    CheckOutDate = checkOut,
                    NumberOfGuests = guests,
                    TotalPrice = totalPrice,
                    Room = availableRooms.First()
                };

                ViewBag.AvailableRooms = availableRooms;
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading booking form");
                TempData["ErrorMessage"] = "Không thể tải form đặt phòng";
                return RedirectToAction("Index", "Rooms");
            }
        }

        // POST: /Book/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var availableRooms = await _bookingService.GetAvailableRoomsAsync(
                    model.Room?.RoomTypeId ?? 0,
                    model.CheckInDate,
                    model.CheckOutDate
                );
                ViewBag.AvailableRooms = availableRooms;
                return View(model);
            }

            try
            {
                // Kiểm tra lại phòng còn trống không
                var isAvailable = await _bookingService.IsRoomAvailableAsync(
                    model.RoomId,
                    model.CheckInDate,
                    model.CheckOutDate
                );

                if (!isAvailable)
                {
                    TempData["ErrorMessage"] = "Phòng không còn trống. Vui lòng chọn phòng khác";
                    return RedirectToAction("Create", new
                    {
                        roomTypeId = model.Room?.RoomTypeId,
                        checkIn = model.CheckInDate,
                        checkOut = model.CheckOutDate,
                        guests = model.NumberOfGuests
                    });
                }

                // Tìm hoặc tạo khách hàng
                var customer = await _customerRepository.GetByPhoneAsync(model.CustomerPhone);

                if (customer == null)
                {
                    // Tạo khách hàng mới
                    customer = new Customer
                    {
                        FullName = model.CustomerName,
                        Phone = model.CustomerPhone,
                        Email = model.CustomerEmail,
                        IdentityCard = model.IdentityCard,
                        Address = model.Address,
                        CreatedAt = DateTime.Now
                    };

                    await _customerRepository.AddAsync(customer);
                    await _customerRepository.SaveChangesAsync();
                }

                // Tính lại tổng tiền
                var room = await _roomService.GetRoomByIdAsync(model.RoomId);
                if (room == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy phòng";
                    return RedirectToAction("Index", "Rooms");
                }

                var totalPrice = await _bookingService.CalculateTotalPriceAsync(
                    room.RoomTypeId,
                    model.CheckInDate,
                    model.CheckOutDate
                );

                // ✅ TÍNH SỐ ĐÊM
                int numberOfNights = (model.CheckOutDate.Date - model.CheckInDate.Date).Days;

                // Validate số đêm
                if (numberOfNights <= 0)
                {
                    TempData["ErrorMessage"] = "Ngày trả phòng phải sau ngày nhận phòng";
                    return RedirectToAction("Create", new
                    {
                        roomTypeId = room.RoomTypeId,
                        checkIn = model.CheckInDate,
                        checkOut = model.CheckOutDate,
                        guests = model.NumberOfGuests
                    });
                }

                // Tạo booking
                var booking = new Booking
                {
                    CustomerId = customer.CustomerId,
                    RoomId = model.RoomId,
                    CheckInDate = model.CheckInDate,
                    CheckOutDate = model.CheckOutDate,
                    NumberOfNights = numberOfNights, // ✅ SET GIÁ TRỊ Ở ĐÂY
                    NumberOfGuests = model.NumberOfGuests,
                    SpecialRequests = model.SpecialRequests,
                    TotalPrice = totalPrice,
                    DepositAmount = model.DepositAmount,
                    Status = BookingStatus.Pending,
                    BookingDate = DateTime.Now,
                    CreatedAt = DateTime.Now
                };

                await _bookingService.CreateBookingAsync(booking);

                TempData["SuccessMessage"] = $"Đặt phòng thành công! Mã đặt phòng: #{booking.BookingId}";
                return RedirectToAction("Confirmation", new { id = booking.BookingId });
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                var availableRooms = await _bookingService.GetAvailableRoomsAsync(
                    model.Room?.RoomTypeId ?? 0,
                    model.CheckInDate,
                    model.CheckOutDate
                );
                ViewBag.AvailableRooms = availableRooms;
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating booking");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi đặt phòng. Vui lòng thử lại";
                return View(model);
            }
        }

        // GET: /Book/Confirmation/5
        public async Task<IActionResult> Confirmation(int id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);
                if (booking == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy thông tin đặt phòng";
                    return RedirectToAction("Index", "Home");
                }

                return View(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading confirmation");
                TempData["ErrorMessage"] = "Không thể tải thông tin đặt phòng";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}