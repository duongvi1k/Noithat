using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models.Data;
using NoiThat.Models;

namespace NoiThat.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string tenDangNhap, string matKhau, bool rememberMe = false)
        {
            var user = await _context.NguoiDungs
                .Include(u => u.Quyen)
                .FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap && u.TrangThai == true);

            if (user != null && BCrypt.Net.BCrypt.Verify(matKhau, user.MatKhau))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.TenDangNhap),
                    new Claim("HoTen", user.HoTen ?? user.TenDangNhap),
                    new Claim("MaNguoiDung", user.MaNguoiDung.ToString()),
                };

                if (user.Quyen != null)
                {
                    claims.Add(new Claim(ClaimTypes.Role, user.Quyen.TenQuyen));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = rememberMe,
                    AllowRefresh = true
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                if (user.Quyen != null && user.Quyen.TenQuyen == "Admin")
                {
                    return RedirectToAction("Index", "Admin", new { area = "Admin" });
                }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Tên đăng nhập, mật khẩu không đúng hoặc tài khoản đã bị khóa!";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string tenDangNhap, string matKhau, string xacNhanMatKhau, string hoTen, string email, string soDienThoai)
        {
            if (matKhau != xacNhanMatKhau)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp. Vui lòng nhập lại!";
                return View();
            }

            var checkUser = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap);
            if (checkUser != null)
            {
                ViewBag.Error = "Tên đăng nhập này đã tồn tại. Vui lòng chọn tên khác!";
                return View();
            }

            var newUser = new NguoiDung
            {
                TenDangNhap = tenDangNhap,
                // LƯU MẬT KHẨU ĐÃ ĐƯỢC MÃ HÓA BẰNG BCRYPT VÀO DATABASE
                MatKhau = HashPassword(matKhau),
                HoTen = hoTen,
                Email = email,
                SoDienThoai = soDienThoai,
                TrangThai = true,
                MaQuyen = 2
            };

            _context.NguoiDungs.Add(newUser);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var tenDangNhap = User.Identity.Name;
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap);

            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(string hoTen, string email, string soDienThoai, string diaChi)
        {
            var maNguoiDungStr = User.FindFirst("MaNguoiDung")?.Value;
            if (string.IsNullOrEmpty(maNguoiDungStr)) return RedirectToAction("Login");

            int userId = int.Parse(maNguoiDungStr);
            var user = await _context.NguoiDungs.FindAsync(userId);

            if (user != null)
            {
                user.HoTen = hoTen;
                user.Email = email;
                user.SoDienThoai = soDienThoai;
                user.DiaChi = diaChi;

                _context.Update(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMsg"] = "Cập nhật thông tin thành công!";
            }
            else
            {
                TempData["ErrorMsg"] = "Không tìm thấy tài khoản!";
            }

            return RedirectToAction("Profile");
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            var tenDangNhap = User.Identity.Name;
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap);

            if (user != null)
            {
                // KIỂM TRA MẬT KHẨU CŨ BẰNG BCRYPT
                if (!BCrypt.Net.BCrypt.Verify(matKhauCu, user.MatKhau))
                {
                    TempData["ErrorMsg"] = "Mật khẩu cũ không chính xác!";
                    return RedirectToAction("Profile");
                }

                if (matKhauMoi != xacNhanMatKhau)
                {
                    TempData["ErrorMsg"] = "Mật khẩu xác nhận không khớp!";
                    return RedirectToAction("Profile");
                }

                // LƯU MẬT KHẨU MỚI ĐÃ ĐƯỢC MÃ HÓA BẰNG BCRYPT
                user.MatKhau = HashPassword(matKhauMoi);
                _context.Update(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMsg"] = "Đổi mật khẩu thành công!";
            }
            return RedirectToAction("Profile");
        }

       
        [Authorize]
        public async Task<IActionResult> Orders()
        {
            var maNguoiDungStr = User.FindFirst("MaNguoiDung")?.Value;
            if (string.IsNullOrEmpty(maNguoiDungStr)) return RedirectToAction("Login");

            int maNguoiDung = int.Parse(maNguoiDungStr);

            var orders = await _context.DonHangs
                .Include(d => d.MaTrangThaiDonHangNavigation)
                .Where(d => d.MaNguoiDung == maNguoiDung)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View(orders);
        }

        [Authorize]
        public async Task<IActionResult> OrderDetail(int id)
        {
            var maNguoiDungStr = User.FindFirst("MaNguoiDung")?.Value;
            int maNguoiDung = int.Parse(maNguoiDungStr);

            var order = await _context.DonHangs
                .Include(d => d.MaNguoiDungNavigation)
                .Include(d => d.MaTrangThaiDonHangNavigation)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(d => d.MaDonHang == id && d.MaNguoiDung == maNguoiDung);

            if (order == null) return NotFound();

            return View(order);
        }
    }
}