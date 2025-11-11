using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nhom6.Models
{
    public class RoomType
    {
        [Key]
        public int RoomTypeId { get; set; }

        [Required(ErrorMessage = "Tên loại phòng là bắt buộc")]
        [StringLength(50)]
        [Display(Name = "Tên loại phòng")]
        public string TypeName { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá cơ bản (VNĐ/đêm)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal BasePrice { get; set; }

        [Required]
        [Display(Name = "Sức chứa (người)")]
        [Range(1, 10, ErrorMessage = "Sức chứa từ 1-10 người")]
        public int Capacity { get; set; }

        [StringLength(50)]
        [Display(Name = "Loại giường")]
        public string? BedType { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Diện tích (m²)")]
        public decimal? RoomSize { get; set; }

        [Display(Name = "Tiện nghi")]
        public string? Amenities { get; set; }

        [Display(Name = "Ảnh đại diện")]
        public string? PrimaryImageUrl { get; set; }

        [Display(Name = "Còn kinh doanh")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
        public virtual ICollection<RoomImage> RoomImages { get; set; } = new List<RoomImage>();
        public virtual ICollection<SeasonalPrice> SeasonalPrices { get; set; } = new List<SeasonalPrice>();
    }
}
