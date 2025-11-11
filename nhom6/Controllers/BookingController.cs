using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using nhom6.Models;
using nhom6.Repositories1;
using nhom6.Services;
using nhom6.ViewModels;
namespace nhom6.Controllers
{
    public class BookingController : BaseController
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;
        private readonly ICustomerRepository _customerRepository;
        private readonly IRoomTypeRepository _roomTypeRepository;

        public BookingController(
            IBookingService bookingService,
            IRoomService roomService,
            ICustomerRepository customerRepository,
            IRoomTypeRepository roomTypeRepository)
        {
            _bookingService = bookingService;
            _roomService = roomService;
            _customerRepository = customerRepository;
            _roomTypeRepository = roomTypeRepository;
        }

        // GET: /Booking
        public async Task<IActionResult> Index(BookingStatus? status, DateTime? startDate, DateTime? endDate)
        {
            var bookings = await _bookingService.GetAllBookingsAsync();

            // Lọc theo trạng thái
            if (status.HasValue)
            {
                bookings = bookings.Where(b => b.Status == status.Value);
            }

            // Lọc theo khoảng thời gian
            if (startDate.HasValue)
            {
                bookings = bookings.Where(b => b.CheckInDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                bookings = bookings.Where(b => b.CheckOutDate <= endDate.Value);
            }

            ViewBag.SelectedStatus = status;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;

            return View(bookings.OrderByDescending(b => b.BookingDate));
        }

        // GET: /Booking/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                ShowErrorMessage("Không tìm thấy đặt phòng");
                return RedirectToAction(nameof(Index));
            }

            return View(booking);
        }

        // GET: /Booking/Search
        public async Task<IActionResult> Search()
        {
            await LoadRoomTypesSelectList();

            var model = new BookingSearchViewModel
            {
                CheckInDate = DateTime.Today,
                CheckOutDate = DateTime.Today.AddDays(1)
            };

            return View(model);
        }

        // POST: /Booking/Search
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Search(BookingSearchViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadRoomTypesSelectList();
                return View(model);
            }

            if (model.CheckOutDate <= model.CheckInDate)
            {
                ModelState.AddModelError("", "Ngày trả phòng phải sau ngày nhận phòng");
                await LoadRoomTypesSelectList();
                return View(model);
            }

            // Tìm phòng trống
            var availableRoomTypes = await _roomService.SearchAvailableRoomTypesAsync(
                model.CheckInDate,
                model.CheckOutDate,
                model.NumberOfGuests
            );

            ViewBag.SearchModel = model;
            return View("SearchResults", availableRoomTypes);
        }

        // GET: /Booking/Create
        public async Task<IActionResult> Create(int? roomTypeId, DateTime? checkIn, DateTime? checkOut)
        {
            var model = new BookingCreateViewModel();

            if (checkIn.HasValue && checkOut.HasValue)
            {
                model.CheckInDate = checkIn.Value;
                model.CheckOutDate = checkOut.Value;
            }
            else
            {
                model.CheckInDate = DateTime.Today;
                model.CheckOutDate = DateTime.Today.AddDays(1);
            }

            // Nếu có chọn loại phòng, tìm phòng trống
            if (roomTypeId.HasValue && checkIn.HasValue && checkOut.HasValue)
            {
                var availableRooms = await _bookingService.GetAvailableRoomsAsync(
                    roomTypeId.Value,
                    checkIn.Value,
                    checkOut.Value
                );

                if (availableRooms.Any())
                {
                    var firstRoom = availableRooms.First();
                    model.RoomId = firstRoom.RoomId;
                    model.Room = firstRoom;
                    model.TotalPrice = await _bookingService.CalculateTotalPriceAsync(
                        roomTypeId.Value,
                        checkIn.Value,
                        checkOut.Value
                    );
                }

                ViewBag.AvailableRooms = new SelectList(availableRooms, "RoomId", "RoomNumber");
            }

            await LoadRoomTypesSelectList();
            return View(model);
        }

        // POST: /Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadRoomTypesSelectList();
                return View(model);
            }

            try
            {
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

                // Tạo booking
                var booking = new Booking
                {
                    CustomerId = customer.CustomerId,
                    RoomId = model.RoomId,
                    CheckInDate = model.CheckInDate,
                    CheckOutDate = model.CheckOutDate,
                    NumberOfGuests = model.NumberOfGuests,
                    SpecialRequests = model.SpecialRequests,
                    DepositAmount = model.DepositAmount,
                    CreatedByUserId = CurrentUserId,
                    Status = BookingStatus.Pending
                };

                await _bookingService.CreateBookingAsync(booking);

                ShowSuccessMessage($"Đã tạo đặt phòng #{booking.BookingId} thành công");
                return RedirectToAction(nameof(Details), new { id = booking.BookingId });
            }
            catch (InvalidOperationException ex)
            {
                ShowErrorMessage(ex.Message);
                await LoadRoomTypesSelectList();
                return View(model);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi: {ex.Message}");
                await LoadRoomTypesSelectList();
                return View(model);
            }
        }

        // POST: /Booking/Confirm/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);
                if (booking == null)
                {
                    ShowErrorMessage("Không tìm thấy đặt phòng");
                    return RedirectToAction(nameof(Index));
                }

                booking.Status = BookingStatus.Confirmed;
                booking.UpdatedAt = DateTime.Now;

                await _bookingService.UpdateBookingAsync(booking);
                ShowSuccessMessage("Đã xác nhận đặt phòng thành công");
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi: {ex.Message}");
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: /Booking/CheckIn/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int id)
        {
            try
            {
                var result = await _bookingService.CheckInAsync(id);
                if (result)
                {
                    ShowSuccessMessage("Check-in thành công");
                }
                else
                {
                    ShowErrorMessage("Không thể check-in");
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowErrorMessage(ex.Message);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi: {ex.Message}");
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: /Booking/CheckOut/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOut(int id)
        {
            try
            {
                var result = await _bookingService.CheckOutAsync(id);
                if (result)
                {
                    ShowSuccessMessage("Check-out thành công");
                }
                else
                {
                    ShowErrorMessage("Không thể check-out");
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowErrorMessage(ex.Message);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi: {ex.Message}");
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: /Booking/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, string reason)
        {
            try
            {
                var result = await _bookingService.CancelBookingAsync(id, reason);
                if (result)
                {
                    ShowSuccessMessage("Đã hủy đặt phòng thành công");
                }
                else
                {
                    ShowErrorMessage("Không thể hủy đặt phòng");
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowErrorMessage(ex.Message);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi: {ex.Message}");
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // API: Get available rooms
        [HttpGet]
        public async Task<JsonResult> GetAvailableRooms(int roomTypeId, DateTime checkIn, DateTime checkOut)
        {
            try
            {
                var rooms = await _bookingService.GetAvailableRoomsAsync(roomTypeId, checkIn, checkOut);
                var totalPrice = await _bookingService.CalculateTotalPriceAsync(roomTypeId, checkIn, checkOut);

                return Json(new
                {
                    success = true,
                    rooms = rooms.Select(r => new
                    {
                        roomId = r.RoomId,
                        roomNumber = r.RoomNumber,
                        floor = r.FloorNumber,
                        viewType = r.ViewType
                    }),
                    totalPrice = totalPrice
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Helper
        private async Task LoadRoomTypesSelectList(int? selectedId = null)
        {
            var roomTypes = await _roomTypeRepository.GetActiveRoomTypesAsync();
            ViewBag.RoomTypes = new SelectList(roomTypes, "RoomTypeId", "TypeName", selectedId);
        }
    }
}
