// ================================================================
// FILE: Controllers/RoomsController.cs
// Controller để khách hàng xem phòng (Public - không cần đăng nhập)
// ================================================================

using nhom6.Models;
using nhom6.Services;
using nhom6.ViewModels;
using Microsoft.AspNetCore.Mvc;


namespace HotelBookingSystem.Controllers
{
    
    public class RoomsController : Controller
    {
        private readonly IRoomService _roomService;
        private readonly IBookingService _bookingService;
        private readonly ILogger<RoomsController> _logger;

        public RoomsController(
            IRoomService roomService,
            IBookingService bookingService,
            ILogger<RoomsController> logger)
        {
            _roomService = roomService;
            _bookingService = bookingService;
            _logger = logger;
        }

        // GET: /Rooms
        // GET: /Rooms/Index
        public async Task<IActionResult> Index(int? capacity, decimal? maxPrice, string? sortBy)
        {
            try
            {
                var roomTypes = await _roomService.GetActiveRoomTypesAsync();

                // Lọc theo sức chứa
                if (capacity.HasValue)
                {
                    roomTypes = roomTypes.Where(rt => rt.Capacity >= capacity.Value);
                }

                // Lọc theo giá
                if (maxPrice.HasValue)
                {
                    roomTypes = roomTypes.Where(rt => rt.BasePrice <= maxPrice.Value);
                }

                // Sắp xếp
                roomTypes = sortBy switch
                {
                    "price_asc" => roomTypes.OrderBy(rt => rt.BasePrice),
                    "price_desc" => roomTypes.OrderByDescending(rt => rt.BasePrice),
                    "capacity_asc" => roomTypes.OrderBy(rt => rt.Capacity),
                    "capacity_desc" => roomTypes.OrderByDescending(rt => rt.Capacity),
                    _ => roomTypes.OrderBy(rt => rt.BasePrice)
                };

                ViewBag.CurrentCapacity = capacity;
                ViewBag.CurrentMaxPrice = maxPrice;
                ViewBag.CurrentSortBy = sortBy;

                return View(roomTypes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading rooms list");
                TempData["ErrorMessage"] = "Không thể tải danh sách phòng";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: /Rooms/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var roomType = await _roomService.GetRoomTypeByIdAsync(id);

                if (roomType == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy loại phòng";
                    return RedirectToAction("Index");
                }

                return View(roomType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading room details");
                TempData["ErrorMessage"] = "Không thể tải thông tin phòng";
                return RedirectToAction("Index");
            }
        }

       

        // GET: /Rooms/Search - TÌM KIẾM NÂNG CAO
        public async Task<IActionResult> Search(
            DateTime? checkIn,
            DateTime? checkOut,
            int? guests,
            decimal? minPrice,
            decimal? maxPrice,
            string? sortBy)
        {
            try
            {
                // Tạo ViewModel với giá trị mặc định
                var viewModel = new BookingSearchViewModel
                {
                    CheckInDate = checkIn ?? DateTime.Today.AddDays(1),
                    CheckOutDate = checkOut ?? DateTime.Today.AddDays(2),
                    NumberOfGuests = guests ?? 2,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice,
                    SortBy = sortBy
                };

                // Nếu không có ngày, chỉ hiển thị form
                if (!checkIn.HasValue || !checkOut.HasValue)
                {
                    return View(viewModel);
                }

                // Validate dates
                if (viewModel.CheckOutDate <= viewModel.CheckInDate)
                {
                    TempData["ErrorMessage"] = "Ngày trả phòng phải sau ngày nhận phòng";
                    viewModel.AvailableRoomTypes = new List<RoomType>();
                    return View(viewModel);
                }

                // Tìm phòng trống theo ngày và sức chứa
                var availableRoomTypes = await _roomService.SearchAvailableRoomTypesAsync(
                    viewModel.CheckInDate,
                    viewModel.CheckOutDate,
                    viewModel.NumberOfGuests
                );

                // ==== LỌC THEO GIÁ ====
                if (minPrice.HasValue)
                {
                    availableRoomTypes = availableRoomTypes.Where(rt => rt.BasePrice >= minPrice.Value);
                }

                if (maxPrice.HasValue)
                {
                    availableRoomTypes = availableRoomTypes.Where(rt => rt.BasePrice <= maxPrice.Value);
                }

                // ==== SẮP XẾP ====
                availableRoomTypes = sortBy switch
                {
                    "price_asc" => availableRoomTypes.OrderBy(rt => rt.BasePrice),
                    "price_desc" => availableRoomTypes.OrderByDescending(rt => rt.BasePrice),
                    "capacity_asc" => availableRoomTypes.OrderBy(rt => rt.Capacity),
                    "capacity_desc" => availableRoomTypes.OrderByDescending(rt => rt.Capacity),
                    "name_asc" => availableRoomTypes.OrderBy(rt => rt.TypeName),
                    "name_desc" => availableRoomTypes.OrderByDescending(rt => rt.TypeName),
                    _ => availableRoomTypes.OrderBy(rt => rt.BasePrice) 
                };

                
                viewModel.AvailableRoomTypes = availableRoomTypes.ToList();

                
                ViewBag.CheckInDate = viewModel.CheckInDate;
                ViewBag.CheckOutDate = viewModel.CheckOutDate;
                ViewBag.NumberOfGuests = viewModel.NumberOfGuests;
                ViewBag.NumberOfNights = viewModel.NumberOfNights;
                ViewBag.ResultCount = viewModel.AvailableRoomTypes.Count();

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching rooms");
                TempData["ErrorMessage"] = "Không thể tìm kiếm phòng. Vui lòng thử lại";

                var emptyViewModel = new BookingSearchViewModel
                {
                    CheckInDate = checkIn ?? DateTime.Today.AddDays(1),
                    CheckOutDate = checkOut ?? DateTime.Today.AddDays(2),
                    NumberOfGuests = guests ?? 2,
                    AvailableRoomTypes = new List<RoomType>()
                };

                return View(emptyViewModel);
            }
        }

        // POST: /Rooms/CheckAvailability
        [HttpPost]
        public async Task<IActionResult> CheckAvailability(int roomTypeId, DateTime checkIn, DateTime checkOut)
        {
            try
            {
                var availableRooms = await _bookingService.GetAvailableRoomsAsync(
                    roomTypeId,
                    checkIn,
                    checkOut
                );

                var totalPrice = await _bookingService.CalculateTotalPriceAsync(
                    roomTypeId,
                    checkIn,
                    checkOut
                );

                return Json(new
                {
                    success = true,
                    availableRooms = availableRooms.Count(),
                    totalPrice = totalPrice,
                    nights = (checkOut - checkIn).Days
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}