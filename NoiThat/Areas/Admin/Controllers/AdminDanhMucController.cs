using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models; 
using NoiThat.Models.Data; 

namespace NoiThat.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] 
    public class AdminDanhMucController : Controller
    {
        private readonly AppDbContext _context;

        public AdminDanhMucController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var danhMucs = await _context.DanhMucs.ToListAsync();
            return View(danhMucs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DanhMuc danhMuc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(danhMuc);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm danh mục thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(danhMuc);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc == null) return NotFound();

            return View(danhMuc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DanhMuc danhMuc)
        {
            if (id != danhMuc.MaDanhMuc) return NotFound(); 

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(danhMuc);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật danh mục thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DanhMucExists(danhMuc.MaDanhMuc)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(danhMuc);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc != null)
            {
                try
                {
                    _context.DanhMucs.Remove(danhMuc);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Đã xóa danh mục thành công!";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "Không thể xóa! Danh mục này đang chứa sản phẩm. Vui lòng xóa hoặc chuyển các sản phẩm bên trong sang danh mục khác trước.";
                }
                catch (Exception ex) 
                {
                    TempData["Error"] = $"Đã xảy ra lỗi: {ex.Message}";
                }
            }
            else
            {
                TempData["Error"] = "Không tìm thấy danh mục cần xóa.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DanhMucExists(int id)
        {
            return _context.DanhMucs.Any(e => e.MaDanhMuc == id); 
        }
    }
}