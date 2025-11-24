using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using nhom6.Data;
using nhom6.Models;
using nhom6.Repositories1;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace nhom6.Controllers
{
    public class ReportController : BaseController
    {
        private readonly ApplicationDbContext _db;
        private readonly IRoomRepository _roomRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IPaymentRepository _paymentRepository;

        public ReportController(
            ApplicationDbContext db,
            IRoomRepository roomRepository,
            IBookingRepository bookingRepository,
            IPaymentRepository paymentRepository)
        {
            _db = db;
            _roomRepository = roomRepository;
            _bookingRepository = bookingRepository;
            _paymentRepository = paymentRepository;
        }

        // =============================
        //      HIỂN THỊ DASHBOARD
        // =============================
        public async Task<IActionResult> Index()
        {
            try
            {
                DateTime today = DateTime.Today;
                var startOfMonth = new DateTime(today.Year, today.Month, 1);
                var startOfYear = new DateTime(today.Year, 1, 1);

                // ✅ Thống kê phòng - GIỐNG Dashboard
                var allRooms = await _roomRepository.GetAllAsync();
                int tongPhong = allRooms.Count();
                int phongTrong = allRooms.Count(r => r.Status == RoomStatus.Available);
                int phongDangDung = allRooms.Count(r => r.Status == RoomStatus.Occupied);

                double congSuatPhong = tongPhong > 0
                    ? (double)phongDangDung / tongPhong * 100 : 0;

                // ✅ Doanh thu - GIỐNG Dashboard (dùng Repository)
                decimal doanhThuHomNay = await _paymentRepository.GetTotalRevenueByDateAsync(today);
                decimal doanhThuThangNay = await _bookingRepository.GetTotalRevenueAsync(startOfMonth, today);
                decimal doanhThuNamNay = await _bookingRepository.GetTotalRevenueAsync(startOfYear, today);

                // ✅ Thống kê booking - GIỐNG Dashboard
                var todayCheckIns = await _bookingRepository.GetTodayCheckInsAsync();
                int soKhachHomNay = todayCheckIns.Count();

                int soBookingHomNay = _db.Bookings
                    .Count(b => b.CreatedAt.Date == today);

                var model = new ReportViewModel
                {
                    TongPhong = tongPhong,
                    PhongTrong = phongTrong,
                    PhongDangDung = phongDangDung,
                    CongSuatPhong = congSuatPhong,

                    DoanhThuHomNay = doanhThuHomNay,
                    DoanhThuThangNay = doanhThuThangNay,
                    DoanhThuNamNay = doanhThuNamNay,

                    SoKhachHomNay = soKhachHomNay,
                    SoBookingHomNay = soBookingHomNay
                };

                return View(model);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi khi tải báo cáo: {ex.Message}");
                return View(new ReportViewModel());
            }
        }

        // =============================
        //         EXPORT EXCEL
        // =============================
        public async Task<IActionResult> ExportExcel()
        {
            try
            {
                DateTime today = DateTime.Today;
                var startOfMonth = new DateTime(today.Year, today.Month, 1);
                var startOfYear = new DateTime(today.Year, 1, 1);

                // ✅ Dùng cùng logic với Index()
                var allRooms = await _roomRepository.GetAllAsync();
                int tongPhong = allRooms.Count();
                int phongTrong = allRooms.Count(r => r.Status == RoomStatus.Available);
                int phongDangDung = allRooms.Count(r => r.Status == RoomStatus.Occupied);

                double congSuatPhong = tongPhong > 0
                    ? (double)phongDangDung / tongPhong * 100 : 0;

                decimal doanhThuHomNay = await _paymentRepository.GetTotalRevenueByDateAsync(today);
                decimal doanhThuThangNay = await _bookingRepository.GetTotalRevenueAsync(startOfMonth, today);
                decimal doanhThuNamNay = await _bookingRepository.GetTotalRevenueAsync(startOfYear, today);

                var todayCheckIns = await _bookingRepository.GetTodayCheckInsAsync();
                int soKhachHomNay = todayCheckIns.Count();

                int soBookingHomNay = _db.Bookings
                    .Count(b => b.CreatedAt.Date == today);

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("BaoCaoTongQuan");

                    // Title
                    ws.Cell("A1").Value = "BÁO CÁO TỔNG QUAN KHÁCH SẠN";
                    ws.Range("A1:B1").Merge().Style.Font.Bold = true;
                    ws.Range("A1:B1").Style.Font.FontSize = 16;
                    ws.Range("A1:B1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell("A2").Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
                    ws.Range("A2:B2").Merge();

                    // Header
                    ws.Cell("A4").Value = "Chỉ tiêu";
                    ws.Cell("B4").Value = "Giá trị";
                    ws.Range("A4:B4").Style.Font.Bold = true;
                    ws.Range("A4:B4").Style.Fill.BackgroundColor = XLColor.LightGray;
                    ws.Range("A4:B4").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    int row = 5;

                    // Phòng
                    ws.Cell(row, 1).Value = "Tổng số phòng";
                    ws.Cell(row++, 2).Value = tongPhong;

                    ws.Cell(row, 1).Value = "Phòng trống";
                    ws.Cell(row, 2).Value = phongTrong;
                    ws.Cell(row++, 2).Style.Font.FontColor = XLColor.Green;

                    ws.Cell(row, 1).Value = "Phòng đang sử dụng";
                    ws.Cell(row, 2).Value = phongDangDung;
                    ws.Cell(row++, 2).Style.Font.FontColor = XLColor.Orange;

                    ws.Cell(row, 1).Value = "Công suất phòng (%)";
                    ws.Cell(row++, 2).Value = congSuatPhong.ToString("0.0") + "%";

                    row++; // Empty row

                    // Doanh thu
                    ws.Cell(row, 1).Value = "DOANH THU";
                    ws.Cell(row++, 1).Style.Font.Bold = true;

                    ws.Cell(row, 1).Value = "Doanh thu hôm nay";
                    ws.Cell(row, 2).Value = doanhThuHomNay;
                    ws.Cell(row++, 2).Style.NumberFormat.Format = "#,##0 ₫";

                    ws.Cell(row, 1).Value = "Doanh thu tháng này";
                    ws.Cell(row, 2).Value = doanhThuThangNay;
                    ws.Cell(row++, 2).Style.NumberFormat.Format = "#,##0 ₫";

                    ws.Cell(row, 1).Value = "Doanh thu năm nay";
                    ws.Cell(row, 2).Value = doanhThuNamNay;
                    ws.Cell(row++, 2).Style.NumberFormat.Format = "#,##0 ₫";

                    row++; // Empty row

                    // Khách hàng
                    ws.Cell(row, 1).Value = "KHÁCH HÀNG";
                    ws.Cell(row++, 1).Style.Font.Bold = true;

                    ws.Cell(row, 1).Value = "Khách nhận phòng hôm nay";
                    ws.Cell(row++, 2).Value = soKhachHomNay;

                    ws.Cell(row, 1).Value = "Booking mới hôm nay";
                    ws.Cell(row++, 2).Value = soBookingHomNay;

                    // Styling
                    ws.Columns().AdjustToContents();
                    ws.Column(1).Width = 30;
                    ws.Column(2).Width = 20;

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var content = stream.ToArray();

                        return File(
                            content,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"BaoCaoTongQuan_{DateTime.Now:yyyyMMddHHmmss}.xlsx"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi khi xuất Excel: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }
    }
}