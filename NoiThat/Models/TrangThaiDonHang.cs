using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NoiThat.Models;

namespace NoiThat.Models
{
    [Table("TRANG_THAI_DON_HANG")]
    public class TrangThaiDonHang
    {
        [Key]
        public int MaTrangThai { get; set; }

        [Required]
        [StringLength(50)]
        public string TenTrangThai { get; set; }

        // Mối quan hệ 1-N: 1 Trạng thái có nhiều Đơn hàng
        public virtual ICollection<DonHang> DonHangs { get; set; }
    }
}