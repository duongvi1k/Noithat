using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models;
using NoiThat.Models.Data;

namespace NoiThat.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        private async Task<int?> GetCurrentUserId()
        {
            var userName = User.Identity.Name;
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.TenDangNhap == userName);
            return user?.MaNguoiDung;
        }

        public async Task<IActionResult> Index()
        {
            var userId = await GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");


            var gioHang = await _context.GioHangs
                .Include(g => g.ChiTietGioHangs)
                    .ThenInclude(c => c.SanPham)
                .FirstOrDefaultAsync(g => g.MaNguoiDung == userId);


            if (gioHang == null)
            {
                gioHang = new GioHang { ChiTietGioHangs = new List<ChiTietGioHang>() };
            }

            return View(gioHang);
        }


        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var userId = await GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var sanPham = await _context.SanPhams.FindAsync(productId);
            if (sanPham == null) return NotFound();

            // Kiểm tra user đã có Giỏ hàng chưa? Nếu chưa thì tạo mới.
            var gioHang = await _context.GioHangs.FirstOrDefaultAsync(g => g.MaNguoiDung == userId);
            if (gioHang == null)
            {
                gioHang = new GioHang
                {
                    MaNguoiDung = userId.Value,
                    NgayTao = DateTime.Now
                };
                _context.GioHangs.Add(gioHang);
                await _context.SaveChangesAsync(); 
            }

            // Kiểm tra sản phẩm này đã có trong giỏ chưa?
            var chiTiet = await _context.ChiTietGioHangs
                .FirstOrDefaultAsync(c => c.MaGioHang == gioHang.MaGioHang && c.MaSanPham == productId);

            if (chiTiet != null)
            {
                chiTiet.SoLuong += quantity;
                _context.Update(chiTiet);
            }
            else
            {
                chiTiet = new ChiTietGioHang
                {
                    MaGioHang = gioHang.MaGioHang,
                    MaSanPham = productId,
                    SoLuong = quantity,
                    Gia = sanPham.Gia 
                };
                _context.ChiTietGioHangs.Add(chiTiet);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng!";
            return RedirectToAction("Index", "Cart");
        }


        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            var chiTiet = await _context.ChiTietGioHangs.FindAsync(id);
            if (chiTiet != null)
            {
                _context.ChiTietGioHangs.Remove(chiTiet);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ!";
            }
            return RedirectToAction(nameof(Index));
        }

 
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int id, int quantity)
        {
            var chiTiet = await _context.ChiTietGioHangs.FindAsync(id);

            if (chiTiet != null)
            {
                if (quantity > 0)
                {
                    chiTiet.SoLuong = quantity;
                    _context.Update(chiTiet);
                    TempData["Success"] = "Đã cập nhật số lượng!";
                }
                else
                {
                    _context.ChiTietGioHangs.Remove(chiTiet);
                    TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ!";
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> BuyNow(int productId, int quantity = 1)
        {
            var maNguoiDungStr = User.FindFirst("MaNguoiDung")?.Value;

            if (string.IsNullOrEmpty(maNguoiDungStr))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = int.Parse(maNguoiDungStr);

            var sanPham = await _context.SanPhams.FindAsync(productId);
            if (sanPham == null) return NotFound();


            var gioHang = await _context.GioHangs.FirstOrDefaultAsync(g => g.MaNguoiDung == userId);
            if (gioHang == null)
            {
                gioHang = new GioHang { MaNguoiDung = userId, NgayTao = DateTime.Now };
                _context.GioHangs.Add(gioHang);
                await _context.SaveChangesAsync();
            }


            var chiTiet = await _context.ChiTietGioHangs
                .FirstOrDefaultAsync(c => c.MaGioHang == gioHang.MaGioHang && c.MaSanPham == productId);

            if (chiTiet != null)
            {
                chiTiet.SoLuong += quantity;
                _context.Update(chiTiet);
            }
            else
            {
                chiTiet = new ChiTietGioHang
                {
                    MaGioHang = gioHang.MaGioHang,
                    MaSanPham = productId,
                    SoLuong = quantity,
                    Gia = sanPham.Gia
                };
                _context.ChiTietGioHangs.Add(chiTiet);
            }

            await _context.SaveChangesAsync();


            return RedirectToAction("Index", "Checkout");
        }
    }
}