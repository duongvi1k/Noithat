using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models;
using NoiThat.Models.Data;

namespace NoiThat.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminDonHangController : Controller
    {
        private readonly AppDbContext _context;

        public AdminDonHangController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var donHangs = await _context.DonHangs
                .Include(d => d.MaNguoiDungNavigation)
                .Include(d => d.MaTrangThaiDonHangNavigation)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View(donHangs);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var donHang = await _context.DonHangs
                .Include(d => d.MaNguoiDungNavigation)
                .Include(d => d.MaTrangThaiDonHangNavigation)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(c => c.SanPham)
                .FirstOrDefaultAsync(m => m.MaDonHang == id);

            if (donHang == null) return NotFound();

            return View(donHang);
        }

        // ===================================================
        // 3. XÁC NHẬN ĐÃ GIAO THÀNH CÔNG VÀ ĐÃ THANH TOÁN
        // ===================================================
        [HttpGet]
        public async Task<IActionResult> MarkAsDelivered(int id)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng!";
                return RedirectToAction(nameof(Index));
            }

            // Cập nhật trạng thái thanh toán thành "Đã thanh toán" (Mã 2)
            donHang.MaTrangThaiThanhToan = 2;

            // Cập nhật trạng thái đơn hàng thành "Đã hoàn thành/Đã giao"
            // (Dựa theo code hàm Delete cũ của bạn, Mã 4 là Đã giao/Hoàn thành)
            donHang.MaTrangThaiDonHang = 4;

            _context.Update(donHang);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã xác nhận đơn hàng #{id} giao thành công và đã thanh toán!";
            return RedirectToAction(nameof(Index));
        }

        // ===================================================
        // 4. HỦY ĐƠN HÀNG
        // ===================================================
        [HttpGet]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng!";
                return RedirectToAction(nameof(Index));
            }

            // Cập nhật trạng thái đơn hàng thành "Đã hủy" (Mã 5)
            donHang.MaTrangThaiDonHang = 5;

            // KIỂM TRA LOGIC THANH TOÁN
            // Nếu trạng thái thanh toán hiện tại là "Đã thanh toán" (Mã 2)
            if (donHang.MaTrangThaiThanhToan == 2)
            {
                // Chuyển trạng thái thanh toán thành "Hoàn tiền" (Mã 3)
                donHang.MaTrangThaiThanhToan = 3;

                TempData["Success"] = $"Đã hủy đơn hàng #{id}. Vui lòng tiến hành HOÀN TIỀN cho khách hàng!";
            }
            else
            {
                // Nếu khách chưa thanh toán (COD), chỉ thông báo hủy đơn bình thường
                TempData["Success"] = $"Đã hủy đơn hàng #{id} thành công!";
            }

            _context.Update(donHang);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (donHang != null)
            {
                if (donHang.MaTrangThaiDonHang == 4 || donHang.MaTrangThaiThanhToan == 2)
                {
                    TempData["Error"] = "Không thể xóa! Đơn hàng này đã thanh toán hoặc giao thành công. Cần giữ lại dữ liệu để đối soát doanh thu.";
                    return RedirectToAction(nameof(Index)); 
                }

                try
                {
                    _context.ChiTietDonHangs.RemoveRange(donHang.ChiTietDonHangs);
                    _context.DonHangs.Remove(donHang);

                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Đã xóa đơn hàng và các chi tiết liên quan!";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Đã xảy ra lỗi hệ thống khi xóa: {ex.Message}";
                }
            }
            else
            {
                TempData["Error"] = "Không tìm thấy đơn hàng cần xóa.";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> PrintInvoice(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.MaNguoiDungNavigation) 
                .Include(d => d.ChiTietDonHangs)       
                    .ThenInclude(c => c.SanPham) 
                .FirstOrDefaultAsync(m => m.MaDonHang == id);

            if (donHang == null)
            {
                TempData["Error"] = "Không tìm thấy hóa đơn cần in!";
                return RedirectToAction(nameof(Index)); 
            }

            return View(donHang);
        }
    }
}