using System.ComponentModel.DataAnnotations;
using nhom6.Models;

namespace nhom6.ViewModels
{
    public class BookingSearchViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn ngày nhận phòng")]
        [Display(Name = "Ngày nhận phòng")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Vui lòng chọn ngày trả phòng")]
        [Display(Name = "Ngày trả phòng")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(2);

        [Display(Name = "Số khách")]
        [Range(1, 10, ErrorMessage = "Số khách từ 1-10")]
        public int? NumberOfGuests { get; set; } = 2;

        [Display(Name = "Loại phòng")]
        public int? RoomTypeId { get; set; }

        // ==== BỔ SUNG CHO TÌM KIẾM NÂNG CAO ====

        [Display(Name = "Giá tối thiểu")]
        public decimal? MinPrice { get; set; }

        [Display(Name = "Giá tối đa")]
        public decimal? MaxPrice { get; set; }

        [Display(Name = "Sắp xếp theo")]
        public string? SortBy { get; set; }

        // Danh sách kết quả (để hiển thị trong View)
        public IEnumerable<RoomType> AvailableRoomTypes { get; set; } = new List<RoomType>();

        // Số đêm
        public int NumberOfNights
        {
            get
            {
                if (CheckOutDate > CheckInDate)
                    return (CheckOutDate - CheckInDate).Days;
                return 1;
            }
        }
    }
}