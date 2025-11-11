using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nhom6.Models
{
    public class AuditLog
    {
        [Key]
        public int LogId { get; set; }

        [Display(Name = "Người dùng")]
        public int? UserId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Hành động")]
        public string Action { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Bảng")]
        public string TableName { get; set; }

        [Display(Name = "ID bản ghi")]
        public int? RecordId { get; set; }

        [Display(Name = "Giá trị cũ")]
        public string? OldValue { get; set; }

        [Display(Name = "Giá trị mới")]
        public string? NewValue { get; set; }

        [StringLength(50)]
        [Display(Name = "Địa chỉ IP")]
        public string? IpAddress { get; set; }

        [Display(Name = "User Agent")]
        public string? UserAgent { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

    }
}
