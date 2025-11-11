using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nhom6.Models
{
    public class SeasonalPrice
    {
        [Key]
        public int PriceId { get; set; }

        [Required]
        [Display(Name = "Loại phòng")]
        public int RoomTypeId { get; set; }

        [Required]
        [Display(Name = "Ngày bắt đầu")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "Ngày kết thúc")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        [Display(Name = "Loại điều chỉnh")]
        public AdjustmentType AdjustmentType { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá trị điều chỉnh")]
        public decimal AdjustmentValue { get; set; }

        [Display(Name = "Số đêm tối thiểu")]
        public int MinNights { get; set; } = 1;

        [Display(Name = "Độ ưu tiên")]
        public int Priority { get; set; } = 0;

        [StringLength(200)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Đang áp dụng")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("RoomTypeId")]
        public virtual RoomType RoomType { get; set; }
    }
}
