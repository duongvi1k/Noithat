using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NoiThat.Models
{
    [Table("DON_HANG")]
    public class DonHang
    {
        [Key]
        public int MaDonHang { get; set; }
        public int MaNguoiDung { get; set; }
        public DateTime? NgayDat { get; set; }
        public decimal TongTien { get; set; }
        public string DiaChiGiaoHang { get; set; } = null!;
        public int? MaTrangThaiDonHang { get; set; }

        public string? PhuongThucThanhToan { get; set; }
        public int? MaTrangThaiThanhToan { get; set; }


        [ForeignKey("MaNguoiDung")]
        public virtual NguoiDung? MaNguoiDungNavigation { get; set; }

        [ForeignKey("MaTrangThaiDonHang")]
        public virtual TrangThaiDonHang? MaTrangThaiDonHangNavigation { get; set; }

        [ForeignKey("MaTrangThaiThanhToan")]
        public virtual TrangThaiThanhToan? TrangThaiThanhToan { get; set; }

        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();
    }
}