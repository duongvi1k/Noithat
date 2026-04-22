using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models;
using NoiThat.Models.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NoiThat.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TongSanPham = await _context.SanPhams.CountAsync();

            ViewBag.DonChoXuLy = await _context.DonHangs.CountAsync(d => d.MaTrangThaiDonHang == 1);

            ViewBag.TongKhachHang = await _context.NguoiDungs.CountAsync();

            int thangHienTai = DateTime.Now.Month;
            int namHienTai = DateTime.Now.Year;

            decimal doanhThu = await _context.DonHangs
                .Where(d => d.NgayDat.HasValue &&
                            d.NgayDat.Value.Month == thangHienTai &&
                            d.NgayDat.Value.Year == namHienTai &&
                            d.MaTrangThaiThanhToan == 2)
                .SumAsync(d => d.TongTien);

            ViewBag.DoanhThuThang = doanhThu;

            var donHangMoi = await _context.DonHangs
                .Include(d => d.MaNguoiDungNavigation)
                .Include(d => d.MaTrangThaiDonHangNavigation)
                .OrderByDescending(d => d.NgayDat)
                .Take(5) 
                .ToListAsync();

            return View(donHangMoi);
        }
    }
}