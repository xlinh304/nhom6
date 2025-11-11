using nhom6.Models;
using System.ComponentModel.DataAnnotations;

namespace nhom6.ViewModels
{
    public class BookingCreateViewModel
    {
        // Thông tin khách hàng
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [Display(Name = "Họ và tên khách")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string CustomerPhone { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string? CustomerEmail { get; set; }

        [Display(Name = "CMND/CCCD")]
        public string? IdentityCard { get; set; }

        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }

        // Thông tin đặt phòng
        [Required]
        [Display(Name = "Phòng")]
        public int RoomId { get; set; }

        [Required]
        [Display(Name = "Ngày nhận phòng")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required]
        [Display(Name = "Ngày trả phòng")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        [Required]
        [Display(Name = "Số khách")]
        [Range(1, 10)]
        public int NumberOfGuests { get; set; }

        [Display(Name = "Yêu cầu đặc biệt")]
        public string? SpecialRequests { get; set; }

        [Display(Name = "Tiền đặt cọc")]
        public decimal DepositAmount { get; set; }

        // Hiển thị
        public decimal TotalPrice { get; set; }
        public Room? Room { get; set; }
    }
}
