using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NoiThat.Models
{
    [Table("TRANG_THAI_THANH_TOAN")]
    public class TrangThaiThanhToan
    {
        [Key]
        public int MaTrangThai { get; set; }

        [Required]
        [StringLength(50)]
        public string TenTrangThai { get; set; } = null!;

        // Đã sửa: Liên kết trực tiếp sang các Đơn Hàng có trạng thái này
        public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
    }
}