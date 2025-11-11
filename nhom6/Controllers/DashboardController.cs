using nhom6.Repositories1;
using nhom6.ViewModels;
using nhom6.Models;
using Microsoft.AspNetCore.Mvc;
namespace nhom6.Controllers
{
    public class DashboardController : BaseController
    {
        
            private readonly IRoomRepository _roomRepository;
            private readonly IBookingRepository _bookingRepository;
            private readonly IPaymentRepository _paymentRepository;

            public DashboardController(
                IRoomRepository roomRepository,
                IBookingRepository bookingRepository,
                IPaymentRepository paymentRepository)
            {
                _roomRepository = roomRepository;
                _bookingRepository = bookingRepository;
                _paymentRepository = paymentRepository;
            }

            // GET: /Dashboard
            public async Task<IActionResult> Index()
            {
                var viewModel = new DashboardViewModel();

                try
                {
                    // Thống kê phòng
                    var allRooms = await _roomRepository.GetAllAsync();
                    viewModel.TotalRooms = allRooms.Count();
                    viewModel.AvailableRooms = allRooms.Count(r => r.Status == RoomStatus.Available);
                    viewModel.OccupiedRooms = allRooms.Count(r => r.Status == RoomStatus.Occupied);
                    viewModel.MaintenanceRooms = allRooms.Count(r => r.Status == RoomStatus.Maintenance);

                    // Thống kê booking
                    viewModel.TodayCheckIns = (await _bookingRepository.GetTodayCheckInsAsync()).Count();
                    viewModel.TodayCheckOuts = (await _bookingRepository.GetTodayCheckOutsAsync()).Count();
                    viewModel.PendingBookings = await _bookingRepository.GetBookingCountByStatusAsync(BookingStatus.Pending);

                    // Thống kê doanh thu
                    var today = DateTime.Today;
                    var startOfMonth = new DateTime(today.Year, today.Month, 1);
                    var startOfYear = new DateTime(today.Year, 1, 1);

                    viewModel.TodayRevenue = await _paymentRepository.GetTotalRevenueByDateAsync(today);
                    viewModel.MonthRevenue = await _bookingRepository.GetTotalRevenueAsync(startOfMonth, today);
                    viewModel.YearRevenue = await _bookingRepository.GetTotalRevenueAsync(startOfYear, today);

                    // Danh sách check-in/check-out hôm nay
                    viewModel.UpcomingCheckIns = await _bookingRepository.GetTodayCheckInsAsync();
                    viewModel.UpcomingCheckOuts = await _bookingRepository.GetTodayCheckOutsAsync();

                    // Booking gần đây (7 ngày tới)
                    viewModel.RecentBookings = await _bookingRepository.GetUpcomingBookingsAsync(7);
                }
                catch (Exception ex)
                {
                    ShowErrorMessage($"Lỗi khi tải dữ liệu: {ex.Message}");
                }

                return View(viewModel);
            }
        }
    }
