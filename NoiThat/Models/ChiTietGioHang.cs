using NoiThat.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NoiThat.Models
{
    [Table("CHI_TIET_GIO_HANG")]
    public class ChiTietGioHang
    {
        [Key]
        public int MaChiTietGioHang { get; set; }

        public int? MaGioHang { get; set; }

        public int? MaSanPham { get; set; }

        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Gia { get; set; }

        [ForeignKey("MaGioHang")]
        public virtual GioHang GioHang { get; set; }

        [ForeignKey("MaSanPham")]
        public virtual SanPham SanPham { get; set; }
    }
}
