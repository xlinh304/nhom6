using System.ComponentModel.DataAnnotations;

namespace nhom6.ViewModels
{
    public class BookingSearchViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn ngày nhận phòng")]
        [Display(Name = "Ngày nhận phòng")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Vui lòng chọn ngày trả phòng")]
        [Display(Name = "Ngày trả phòng")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(1);

        [Display(Name = "Số khách")]
        [Range(1, 10, ErrorMessage = "Số khách từ 1-10")]
        public int? NumberOfGuests { get; set; }

        [Display(Name = "Loại phòng")]
        public int? RoomTypeId { get; set; }

        public int NumberOfNights
        {
            get
            {
                return (CheckOutDate - CheckInDate).Days;
            }
        }
    }
}
