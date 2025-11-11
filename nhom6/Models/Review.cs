using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nhom6.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        [Required]
        [Display(Name = "Đơn đặt phòng")]
        public int BookingId { get; set; }

        [Required]
        [Display(Name = "Khách hàng")]
        public int CustomerId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Đánh giá từ 1-5 sao")]
        [Display(Name = "Đánh giá tổng thể")]
        public int OverallRating { get; set; }

        [Range(1, 5)]
        [Display(Name = "Độ sạch sẽ")]
        public int? Cleanliness { get; set; }

        [Range(1, 5)]
        [Display(Name = "Dịch vụ")]
        public int? Service { get; set; }

        [Range(1, 5)]
        [Display(Name = "Vị trí")]
        public int? Location { get; set; }

        [Range(1, 5)]
        [Display(Name = "Giá trị")]
        public int? Value { get; set; }

        [Display(Name = "Nhận xét")]
        public string? Comment { get; set; }

        [Display(Name = "Đã duyệt")]
        public bool IsVerified { get; set; } = false;

        [Display(Name = "Hiển thị công khai")]
        public bool IsVisible { get; set; } = true;

        [Display(Name = "Phản hồi từ khách sạn")]
        public string? AdminReply { get; set; }

        [Display(Name = "Ngày phản hồi")]
        public DateTime? ReplyDate { get; set; }

        [Display(Name = "Ngày đánh giá")]
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }
    }
}
