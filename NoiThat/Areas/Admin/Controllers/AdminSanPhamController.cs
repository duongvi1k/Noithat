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
    public class AdminSanPhamController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment; // Dùng để xử lý file upload

        public AdminSanPhamController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. XEM DANH SÁCH VÀ TÌM KIẾM SẢN PHẨM
        public async Task<IActionResult> Index(string keyword)
        {

            var query = _context.SanPhams.Include(s => s.DanhMuc).AsQueryable();


            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(s => s.TenSanPham.Contains(keyword));
                ViewBag.Keyword = keyword; 
            }

            var sanPhams = await query.OrderByDescending(s => s.MaSanPham).ToListAsync();
            return View(sanPhams);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham != null)
            {
                try
                {
                    _context.SanPhams.Remove(sanPham);
                    await _context.SaveChangesAsync();

                    if (!string.IsNullOrEmpty(sanPham.HinhAnh))
                    {
                        string imagePath = sanPham.HinhAnh.StartsWith("/")
                            ? Path.Combine(_webHostEnvironment.WebRootPath, sanPham.HinhAnh.TrimStart('/'))
                            : Path.Combine(_webHostEnvironment.WebRootPath, "images", sanPham.HinhAnh);

                        if (System.IO.File.Exists(imagePath))
                        {
                            System.IO.File.Delete(imagePath);
                        }
                    }

                    TempData["Success"] = "Đã xóa sản phẩm và hình ảnh thành công!";
                }
                catch (DbUpdateException)
                {

                    TempData["Error"] = "Không thể xóa! Sản phẩm này đã phát sinh giao dịch (đã nằm trong đơn hàng của khách). Gợi ý: Hãy bấm 'Sửa' và chuyển Trạng thái sang 'Đã ẩn'.";
                }
                catch (Exception ex) 
                {
                    TempData["Error"] = $"Đã xảy ra lỗi: {ex.Message}";
                }
            }
            else
            {
                TempData["Error"] = "Không tìm thấy sản phẩm cần xóa.";
            }

            return RedirectToAction(nameof(Index));
        }


        public IActionResult Create()
        {
            ViewData["MaDanhMuc"] = new SelectList(_context.DanhMucs, "MaDanhMuc", "TenDanhMuc");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        // Chú ý: Ta thêm tham số IFormFile HinhAnhUpload để hứng cái file ảnh gửi từ máy tính lên
        public async Task<IActionResult> Create(SanPham sanPham, IFormFile HinhAnhUpload)
        {
            // Bỏ qua kiểm tra lỗi của các trường này vì ta sẽ tự xử lý hoặc hệ thống tự sinh ra
            ModelState.Remove("DanhMuc");
            ModelState.Remove("HinhAnh");

            if (ModelState.IsValid)
            {
                // --- XỬ LÝ UPLOAD ẢNH ---
                if (HinhAnhUpload != null && HinhAnhUpload.Length > 0)
                {
                    // Lấy tên file gốc (VD: sofa.jpg)
                    string fileName = Path.GetFileName(HinhAnhUpload.FileName);

                    // Đường dẫn lưu file vào thư mục wwwroot/images
                    string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);

                    // Copy file từ máy tính lên thư mục images của Server
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await HinhAnhUpload.CopyToAsync(stream);
                    }

                    // Lưu tên file vào cột HinhAnh trong Database (để khớp với cách hiển thị lúc nãy ta vừa làm)
                    sanPham.HinhAnh = fileName;
                }

                // Tự động gán ngày thêm là ngày hôm nay nếu chưa có
                if (sanPham.NgayThem == null)
                {
                    sanPham.NgayThem = DateTime.Now;
                }

                _context.Add(sanPham);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }

            // Nếu có lỗi nhập liệu (VD: quên nhập tên), thì trả lại form và load lại danh sách Danh mục
            ViewData["MaDanhMuc"] = new SelectList(_context.DanhMucs, "MaDanhMuc", "TenDanhMuc", sanPham.MaDanhMuc);
            return View(sanPham);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            ViewData["MaDanhMuc"] = new SelectList(_context.DanhMucs, "MaDanhMuc", "TenDanhMuc", sanPham.MaDanhMuc);
            return View(sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SanPham sanPham, IFormFile? HinhAnhUpload)
        {
            if (id != sanPham.MaSanPham) return NotFound();

            ModelState.Remove("DanhMuc");
            ModelState.Remove("HinhAnh");

            if (ModelState.IsValid)
            {
                try
                {
                    // --- XỬ LÝ UPLOAD ẢNH NẾU CÓ ẢNH MỚI ---
                    if (HinhAnhUpload != null && HinhAnhUpload.Length > 0)
                    {
                        string fileName = Path.GetFileName(HinhAnhUpload.FileName);
                        string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await HinhAnhUpload.CopyToAsync(stream);
                        }

                        // Cập nhật tên file mới vào Model
                        sanPham.HinhAnh = fileName;
                    }
                    // Nếu không chọn file mới (HinhAnhUpload == null), thẻ <input type="hidden"> 
                    // ở ngoài View sẽ tự động đẩy cái tên ảnh cũ lên giữ nguyên cho sanPham.HinhAnh

                    _context.Update(sanPham);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật sản phẩm thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SanPhamExists(sanPham.MaSanPham)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            // Nếu có lỗi, load lại dropdown danh mục
            ViewData["MaDanhMuc"] = new SelectList(_context.DanhMucs, "MaDanhMuc", "TenDanhMuc", sanPham.MaDanhMuc);
            return View(sanPham);
        }

        // Hàm phụ trợ kiểm tra sản phẩm có tồn tại không
        private bool SanPhamExists(int id)
        {
            return _context.SanPhams.Any(e => e.MaSanPham == id);
        }
    }
}