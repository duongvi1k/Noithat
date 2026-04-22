using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using NoiThat.Models.Data; 

namespace NoiThat.ViewComponents
{
    public class CartCountViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public CartCountViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int count = 0;

            // Kiểm tra xem người dùng đã đăng nhập chưa
            if (User.Identity.IsAuthenticated)
            {
                var userName = User.Identity.Name;
                // Tính tổng số lượng sản phẩm trong giỏ hàng của User này
                count = await _context.ChiTietGioHangs
                    .Where(c => c.GioHang.NguoiDung.TenDangNhap == userName)
                    .SumAsync(c => (int?)c.SoLuong) ?? 0;
            }

            // Truyền con số này sang View của Component
            return View(count);
        }
    }
}