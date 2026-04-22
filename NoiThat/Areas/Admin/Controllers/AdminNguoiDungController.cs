using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models;
using NoiThat.Models.Data;

namespace NoiThat.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminNguoiDungController : Controller
    {
        private readonly AppDbContext _context;

        public AdminNguoiDungController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var danhSachNguoiDung = await _context.NguoiDungs
                .Include(n => n.Quyen)
                .OrderByDescending(n => n.NgayTao)
                .ToListAsync();

            return View(danhSachNguoiDung);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var nguoiDung = await _context.NguoiDungs.FindAsync(id);
            if (nguoiDung == null) return NotFound();

            ViewData["MaQuyen"] = new SelectList(_context.Quyens, "MaQuyen", "TenQuyen", nguoiDung.MaQuyen);
            return View(nguoiDung);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NguoiDung model)
        {
            if (id != model.MaNguoiDung) return NotFound();

            // Kỹ thuật cập nhật an toàn: Tìm tài khoản cũ trong DB và chỉ sửa những cột cho phép
            var taiKhoanCu = await _context.NguoiDungs.FindAsync(id);
            if (taiKhoanCu == null) return NotFound();

            if (ModelState.IsValid)
            {
                // Admin được phép đổi: Họ tên, Số điện thoại, Địa chỉ, Quyền, Trạng thái
                taiKhoanCu.HoTen = model.HoTen;
                taiKhoanCu.SoDienThoai = model.SoDienThoai;
                taiKhoanCu.DiaChi = model.DiaChi;
                taiKhoanCu.MaQuyen = model.MaQuyen;
                taiKhoanCu.TrangThai = model.TrangThai;
                // Tuyệt đối KHÔNG gán đè taiKhoanCu.MatKhau để tránh làm mất mật khẩu của khách

                _context.Update(taiKhoanCu);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật tài khoản người dùng thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["MaQuyen"] = new SelectList(_context.Quyens, "MaQuyen", "TenQuyen", model.MaQuyen);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var nguoiDung = await _context.NguoiDungs.FindAsync(id);
            if (nguoiDung != null)
            {
                try
                {
                    _context.NguoiDungs.Remove(nguoiDung);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Đã xóa tài khoản thành công!";
                }
                catch (Exception)
                {
                    TempData["Error"] = "Không thể xóa người dùng này vì họ đã có lịch sử đặt hàng. Vui lòng sử dụng tính năng 'Khóa tài khoản'.";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}