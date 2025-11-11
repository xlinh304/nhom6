using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nhom6.Models
{
    public class RoomImage
    {
        [Key]
        public int ImageId { get; set; }

        [Required]
        [Display(Name = "Loại phòng")]
        public int RoomTypeId { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "URL hình ảnh")]
        public string ImageUrl { get; set; }

        [StringLength(200)]
        [Display(Name = "Mô tả")]
        public string? Caption { get; set; }

        [Display(Name = "Thứ tự hiển thị")]
        public int DisplayOrder { get; set; } = 0;

        [Display(Name = "Ảnh chính")]
        public bool IsPrimary { get; set; } = false;

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("RoomTypeId")]
        public virtual RoomType RoomType { get; set; }
    }
}
