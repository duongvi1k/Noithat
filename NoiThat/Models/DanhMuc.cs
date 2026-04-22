using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using NoiThat.Models;

namespace NoiThat.Models
{
    [Table("DANH_MUC")]
    public class DanhMuc
    {
        [Key]
        public int MaDanhMuc { get; set; }

        [Required]
        [StringLength(150)]
        public string TenDanhMuc { get; set; }

        [StringLength(255)]
        public string MoTa { get; set; }

        public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }
}
