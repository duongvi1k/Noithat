using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models;
using NoiThat.Models.Data;

namespace NoiThat.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {

            var danhSachSanPham = await _context.SanPhams.Take(50).ToListAsync();

            ViewBag.SanPhamMoiNhat = danhSachSanPham.OrderBy(x => Guid.NewGuid()).Take(8).ToList();

            ViewBag.SanPhamNoiBat = danhSachSanPham.OrderBy(x => Guid.NewGuid()).Take(8).ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
