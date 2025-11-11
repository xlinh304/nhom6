using nhom6.Models;

namespace nhom6.ViewModels
{
    public class DashboardViewModel
    {
        // Thống kê tổng quan
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int MaintenanceRooms { get; set; }

        // Booking hôm nay
        public int TodayCheckIns { get; set; }
        public int TodayCheckOuts { get; set; }
        public int PendingBookings { get; set; }

        // Doanh thu
        public decimal TodayRevenue { get; set; }
        public decimal MonthRevenue { get; set; }
        public decimal YearRevenue { get; set; }

        // Danh sách
        public IEnumerable<Booking> UpcomingCheckIns { get; set; } = new List<Booking>();
        public IEnumerable<Booking> UpcomingCheckOuts { get; set; } = new List<Booking>();
        public IEnumerable<Booking> RecentBookings { get; set; } = new List<Booking>();
    }
}
