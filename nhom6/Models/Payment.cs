using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nhom6.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        [Display(Name = "Đơn đặt phòng")]
        public int BookingId { get; set; }

        [Required]
        [Display(Name = "Loại thanh toán")]
        public PaymentType PaymentType { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Số tiền")]
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Phương thức thanh toán")]
        public PaymentMethod PaymentMethod { get; set; }

        [Required]
        [Display(Name = "Trạng thái")]
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        [StringLength(100)]
        [Display(Name = "Mã giao dịch")]
        public string? TransactionId { get; set; }

        [StringLength(100)]
        [Display(Name = "Người thanh toán")]
        public string? PaidBy { get; set; }

        [Display(Name = "Nhân viên nhận tiền")]
        public int? ReceivedByUserId { get; set; }

        [Display(Name = "Ngày thanh toán")]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Display(Name = "Ghi chú")]
        public string? Notes { get; set; }

        // Navigation Properties
        [ForeignKey("BookingId")]
        public virtual Booking? Booking { get; set; }

        [ForeignKey("ReceivedByUserId")]
        public virtual User? ReceivedByUser { get; set; }
    }
}
