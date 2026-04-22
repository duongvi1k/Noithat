using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NoiThat.Models
{
    [Table("NGUOI_DUNG")]
    public class NguoiDung
    {
        [Key]
        public int MaNguoiDung { get; set; }

        [StringLength(100)]
        public string TenDangNhap { get; set; }

        [StringLength(255)]
        public string MatKhau { get; set; }

        [StringLength(150)]
        public string ?HoTen { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string ?Email { get; set; }

        [StringLength(20)]
        public string ?SoDienThoai { get; set; }

        [StringLength(255)]
        public string ?DiaChi { get; set; }

        public int? MaQuyen { get; set; }

        public DateTime? NgayTao { get; set; }

        public bool? TrangThai { get; set; }

        [ForeignKey("MaQuyen")]
        public virtual Quyen Quyen { get; set; }

        public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();
        public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
    }
}
