using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models.Data;
using NoiThat.Models;

namespace NoiThat.Controllers 
{
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _context;

        public SanPhamController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return RedirectToAction("Index", "Home");
            }

            var products = await _context.SanPhams
                .Where(p => p.TenSanPham.Contains(keyword))
                .ToListAsync();

            ViewBag.Keyword = keyword;
            return View(products);
        }

        public async Task<IActionResult> Category(int id)
        {
            var products = await _context.SanPhams
                .Where(p => p.MaDanhMuc == id)
                .ToListAsync();

            var category = await _context.DanhMucs.FirstOrDefaultAsync(d => d.MaDanhMuc == id);
            ViewBag.CategoryName = category != null ? category.TenDanhMuc : "Danh mục không tồn tại";

            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var sanPham = await _context.SanPhams
                .Include(s => s.DanhMuc) 
                .FirstOrDefaultAsync(s => s.MaSanPham == id);

            if (sanPham == null) return NotFound();

            var sanPhamsLienQuan = await _context.SanPhams
                .Where(s => s.MaDanhMuc == sanPham.MaDanhMuc && s.MaSanPham != id)
                .Take(4) 
                .ToListAsync();

            ViewBag.SanPhamsLienQuan = sanPhamsLienQuan;

            return View(sanPham);
        }
    }
}