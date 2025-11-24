using Microsoft.AspNetCore.Mvc;
using nhom6.Models;
using nhom6.Services;
using nhom6.ViewModels;
using System.Diagnostics;

namespace nhom6.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRoomService _roomService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            IRoomService roomService,
            ILogger<HomeController> logger)
        {
            _roomService = roomService;
            _logger = logger;
        }

        // GET: /
        // GET: /Home
        // GET: /Home/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                // Lấy danh sách loại phòng để hiển thị
                var roomTypes = await _roomService.GetActiveRoomTypesAsync();

                // Tạo ViewModel với form tìm kiếm mặc định
                var model = new BookingSearchViewModel
                {
                    CheckInDate = DateTime.Today.AddDays(1),
                    CheckOutDate = DateTime.Today.AddDays(2),
                    NumberOfGuests = 2
                };
                var roomTypesWithImages = roomTypes.Select(rt => new
                {
                    rt.RoomTypeId,
                    rt.TypeName,
                    rt.Description,
                    rt.Capacity,
                    rt.BasePrice,
                    rt.RoomSize,
                    rt.BedType,

                    PrimaryImageUrl = rt.RoomImages
                                .Where(i => i.IsPrimary)
                                .OrderBy(i => i.DisplayOrder)
                                .Select(i => i.ImageUrl)
                                .FirstOrDefault()
                                ?? rt.RoomImages.FirstOrDefault()?.ImageUrl
                                ?? "/images/room-placeholder.jpg"
                }).ToList();

                // Trả ra ViewBag
                ViewBag.RoomTypes = roomTypesWithImages;
                ViewBag.RoomTypes = roomTypes;
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading homepage");
                return View(new BookingSearchViewModel());
            }
        }

        // POST: /Home/QuickSearch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult QuickSearch(BookingSearchViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin";
                return RedirectToAction("Index");
            }

            // Chuyển sang trang tìm kiếm với parameters
            return RedirectToAction("Search", "Rooms", new
            {
                checkIn = model.CheckInDate.ToString("yyyy-MM-dd"),
                checkOut = model.CheckOutDate.ToString("yyyy-MM-dd"),
                guests = model.NumberOfGuests
            });
        }

        // GET: /Home/About
        public IActionResult About()
        {
            return View();
        }

        // GET: /Home/Contact
        public IActionResult Contact()
        {
            return View();
        }

        // GET: /Home/Privacy
        public IActionResult Privacy()
        {
            return View();
        }

        // GET: /Home/Error
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

    }
}
