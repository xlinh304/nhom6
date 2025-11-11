using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nhom6.Models
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Số phòng là bắt buộc")]
        [StringLength(10)]
        [Display(Name = "Số phòng")]
        public string RoomNumber { get; set; }

        [Required]
        [Display(Name = "Loại phòng")]
        public int RoomTypeId { get; set; }

        [Required]
        [Display(Name = "Số tầng")]
        public int FloorNumber { get; set; }

        [StringLength(50)]
        [Display(Name = "View")]
        public string? ViewType { get; set; }

        [Required]
        [Display(Name = "Trạng thái")]
        public RoomStatus Status { get; set; } = RoomStatus.Available;

        [Display(Name = "Ghi chú")]
        public string? Notes { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("RoomTypeId")]
        public virtual RoomType RoomType { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
