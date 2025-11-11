using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nhom6.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        [Display(Name = "Khách hàng")]
        public int CustomerId { get; set; }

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

        // COMPUTED PROPERTY - Tính toán trong C#, không lưu database
        [Display(Name = "Số đêm")]
        [NotMapped] // Không tạo cột trong database
        public int NumberOfNights
        {
            get
            {
                if (CheckOutDate > CheckInDate)
                    return (CheckOutDate - CheckInDate).Days;
                return 0;
            }
        }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Tổng tiền")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Tiền đặt cọc")]
        public decimal DepositAmount { get; set; } = 0;

        // COMPUTED PROPERTY - Tính toán trong C#, không lưu database
        [Display(Name = "Còn phải trả")]
        [NotMapped] // Không tạo cột trong database
        [Column(TypeName = "decimal(18,2)")]
        public decimal RemainingAmount
        {
            get
            {
                return TotalPrice - DepositAmount;
            }
        }

        [Required]
        [Display(Name = "Trạng thái")]
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        [Display(Name = "Yêu cầu đặc biệt")]
        public string? SpecialRequests { get; set; }

        [Display(Name = "Thời gian check-in thực tế")]
        public DateTime? CheckedInAt { get; set; }

        [Display(Name = "Thời gian check-out thực tế")]
        public DateTime? CheckedOutAt { get; set; }

        [Display(Name = "Ngày hủy")]
        public DateTime? CancelledAt { get; set; }

        [Display(Name = "Lý do hủy")]
        public string? CancellationReason { get; set; }

        [Display(Name = "Ngày đặt phòng")]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Display(Name = "Người tạo")]
        public int? CreatedByUserId { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Ngày cập nhật")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }

        [ForeignKey("RoomId")]
        public virtual Room Room { get; set; }

        [ForeignKey("CreatedByUserId")]
        public virtual User? CreatedByUser { get; set; }

        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual Review? Review { get; set; }

    }
}
