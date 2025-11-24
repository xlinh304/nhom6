namespace nhom6.Models
{
    using System;
    public class ReportViewModel
    {
        public int TongPhong { get; set; }
        public int PhongTrong { get; set; }
        public int PhongDangDung { get; set; }
        public double CongSuatPhong { get; set; }

        public decimal DoanhThuHomNay { get; set; }
        public decimal DoanhThuThangNay { get; set; }
        public decimal DoanhThuNamNay { get; set; }

        public int SoKhachHomNay { get; set; }
        public int SoBookingHomNay { get; set; }

    }
}
