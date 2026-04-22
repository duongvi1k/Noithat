using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NoiThat.Models
{
    [Table("GIO_HANG")]
    public class GioHang
    {
        [Key]
        public int MaGioHang { get; set; }

        public int? MaNguoiDung { get; set; }

        public DateTime? NgayTao { get; set; }

        [ForeignKey("MaNguoiDung")]
        public virtual NguoiDung NguoiDung { get; set; }

        public virtual ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();
    }
}
