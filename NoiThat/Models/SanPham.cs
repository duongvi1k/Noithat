using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NoiThat.Models
{
    [Table("SAN_PHAM")]
    public class SanPham
    {
        [Key]
        public int MaSanPham { get; set; }

        [Required]
        [StringLength(200)]
        public string TenSanPham { get; set; }

        public string KichThuoc { get; set; }
        public string ChatLieu { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Gia { get; set; }

        public int SoLuong { get; set; }

        [StringLength(255)]
        public string HinhAnh { get; set; }

        public int? MaDanhMuc { get; set; }

        public DateTime? NgayThem { get; set; }

        public bool? TrangThai { get; set; }

        [ForeignKey("MaDanhMuc")]
        public virtual DanhMuc DanhMuc { get; set; }
    }
}
