using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models.Data;
using NoiThat.Models; 

namespace NoiThat.ViewComponents
{
    public class MenuDanhMucViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public MenuDanhMucViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Lấy toàn bộ danh mục từ bảng DANH_MUC mà chúng ta đã tạo ban nãy
            var danhMucs = await _context.DanhMucs.ToListAsync();
            return View(danhMucs);
        }
    }
}