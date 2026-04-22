using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models;
using NoiThat.Models.Data;
using NoiThat.Helpers;

namespace NoiThat.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly AppDbContext _context;
        private readonly string vnp_TmnCode = "2KWYW1R9";
        private readonly string vnp_HashSecret = "FPO1XOCS5R452NZCVNYXUNJ2T1S88PWQ";
        private readonly string vnp_Url = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
        private readonly string vnp_Returnurl = "http://noi-that.runasp.net/Checkout/PaymentConfirm";

        public CheckoutController(AppDbContext context)
        {
            _context = context;
        }

        private async Task<int?> GetCurrentUserId()
        {
            var userName = User.Identity?.Name;
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.TenDangNhap == userName);
            return user?.MaNguoiDung;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? buyNowProductId, int buyNowQuantity = 1)
        {
            var userName = User.Identity?.Name;
            var currentUser = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.TenDangNhap == userName);

            if (currentUser == null) return RedirectToAction("Login", "Account");
            ViewBag.NguoiDung = currentUser;

            GioHang gioHangDisplay;

            if (buyNowProductId.HasValue)
            {
                var sanPham = await _context.SanPhams.FindAsync(buyNowProductId.Value);
                if (sanPham == null) return NotFound();

                gioHangDisplay = new GioHang
                {
                    MaNguoiDung = currentUser.MaNguoiDung,
                    ChiTietGioHangs = new List<ChiTietGioHang>
                    {
                        new ChiTietGioHang
                        {
                            MaSanPham = sanPham.MaSanPham,
                            SanPham = sanPham,
                            SoLuong = buyNowQuantity,
                            Gia = sanPham.Gia 
                        }
                    }
                };

                ViewBag.BuyNowProductId = buyNowProductId;
                ViewBag.BuyNowQuantity = buyNowQuantity;
            }
            else 
            {
                gioHangDisplay = await _context.GioHangs
                    .Include(g => g.ChiTietGioHangs)
                        .ThenInclude(c => c.SanPham)
                    .FirstOrDefaultAsync(g => g.MaNguoiDung == currentUser.MaNguoiDung);

                if (gioHangDisplay == null || !gioHangDisplay.ChiTietGioHangs.Any())
                {
                    TempData["Error"] = "Giỏ hàng của bạn đang trống!";
                    return RedirectToAction("Index", "Cart");
                }
            }

            return View(gioHangDisplay);
        }

        // CẬP NHẬT 2: Xử lý lưu đơn hàng cho cả 2 trường hợp
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string tenNguoiNhan, string soDienThoaiNhan, string diaChiGiaoHang, string phuongThucThanhToan, int? buyNowProductId, int? buyNowQuantity)
        {
            var userId = await GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            // Cập nhật Profile user
            var nguoiDung = await _context.NguoiDungs.FindAsync(userId);
            if (nguoiDung != null)
            {
                nguoiDung.HoTen = tenNguoiNhan;
                nguoiDung.SoDienThoai = soDienThoaiNhan;
                _context.NguoiDungs.Update(nguoiDung);
            }

            decimal tongTien = 0;
            var danhSachChiTiet = new List<ChiTietDonHang>();
            GioHang gioHangDb = null;

            // KIỂM TRA XEM LÀ ĐƠN MUA NGAY HAY ĐƠN GIỎ HÀNG
            if (buyNowProductId.HasValue && buyNowQuantity.HasValue)
            {
                // XỬ LÝ ĐƠN MUA NGAY
                var sanPham = await _context.SanPhams.FindAsync(buyNowProductId.Value);
                if (sanPham == null) return NotFound();

                tongTien = sanPham.Gia * buyNowQuantity.Value;
                danhSachChiTiet.Add(new ChiTietDonHang
                {
                    MaSanPham = sanPham.MaSanPham,
                    SoLuong = buyNowQuantity.Value,
                    Gia = sanPham.Gia
                });
            }
            else
            {
                // XỬ LÝ ĐƠN GIỎ HÀNG
                gioHangDb = await _context.GioHangs.Include(g => g.ChiTietGioHangs).FirstOrDefaultAsync(g => g.MaNguoiDung == userId);
                if (gioHangDb == null || !gioHangDb.ChiTietGioHangs.Any()) return RedirectToAction("Index", "Cart");

                tongTien = gioHangDb.ChiTietGioHangs.Sum(c => c.SoLuong * c.Gia);
                foreach (var item in gioHangDb.ChiTietGioHangs)
                {
                    danhSachChiTiet.Add(new ChiTietDonHang
                    {
                        MaSanPham = item.MaSanPham,
                        SoLuong = item.SoLuong,
                        Gia = item.Gia
                    });
                }
            }

            // TẠO ĐƠN HÀNG
            var donHang = new DonHang
            {
                MaNguoiDung = userId.Value,
                DiaChiGiaoHang = diaChiGiaoHang,
                NgayDat = DateTime.Now,
                MaTrangThaiDonHang = 1,
                TongTien = tongTien,
                PhuongThucThanhToan = phuongThucThanhToan,
                MaTrangThaiThanhToan = 1
            };

            _context.DonHangs.Add(donHang);
            await _context.SaveChangesAsync();

            var orderId = donHang.MaDonHang;

            foreach (var ct in danhSachChiTiet)
            {
                ct.MaDonHang = orderId;
                _context.ChiTietDonHangs.Add(ct);

                var sp = await _context.SanPhams.FindAsync(ct.MaSanPham);
                if (sp != null)
                {
                    sp.SoLuong -= ct.SoLuong;
                    if (sp.SoLuong < 0) sp.SoLuong = 0;
                    _context.SanPhams.Update(sp);
                }
            }

            if (gioHangDb != null)
            {
                _context.ChiTietGioHangs.RemoveRange(gioHangDb.ChiTietGioHangs);
                _context.GioHangs.Remove(gioHangDb);
            }

            await _context.SaveChangesAsync();

            if (phuongThucThanhToan == "VNPAY")
            {
                VnPayLibrary vnpay = new VnPayLibrary();
                vnpay.AddRequestData("vnp_Version", "2.1.0");
                vnpay.AddRequestData("vnp_Command", "pay");
                vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);

                long amountInVnd = Convert.ToInt64(tongTien * 100);
                vnpay.AddRequestData("vnp_Amount", amountInVnd.ToString());

                vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
                vnpay.AddRequestData("vnp_CurrCode", "VND");
                vnpay.AddRequestData("vnp_IpAddr", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1");
                vnpay.AddRequestData("vnp_Locale", "vn");
                vnpay.AddRequestData("vnp_OrderInfo", "Thanh toan don hang: " + orderId);
                vnpay.AddRequestData("vnp_OrderType", "other");
                vnpay.AddRequestData("vnp_ReturnUrl", vnp_Returnurl);
                vnpay.AddRequestData("vnp_TxnRef", orderId.ToString());

                string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);
                return Redirect(paymentUrl);
            }

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> PaymentConfirm()
        {
            if (Request.QueryString.HasValue)
            {
                var vnpayData = Request.Query;
                VnPayLibrary vnpay = new VnPayLibrary();

                // Lấy toàn bộ dữ liệu do VNPAY trả về URL
                foreach (var (key, value) in vnpayData)
                {
                    if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                    {
                        vnpay.AddResponseData(key, value.ToString());
                    }
                }

                // Lấy thông tin quan trọng
                string orderIdStr = vnpay.GetResponseData("vnp_TxnRef");
                string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
                string vnp_SecureHash = Request.Query["vnp_SecureHash"].ToString();

                // Kiểm tra chữ ký bảo mật (Chống giả mạo thanh toán)
                // vnp_HashSecret đã được bạn khai báo trên đầu Controller
                bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret);

                if (checkSignature)
                {
                    int orderId = Convert.ToInt32(orderIdStr);
                    var donHang = await _context.DonHangs.FindAsync(orderId);

                    if (vnp_ResponseCode == "00")
                    {
                        // "00" là mã thành công của VNPAY
                        if (donHang != null)
                        {
                            donHang.MaTrangThaiThanhToan = 2; // 2 = Đã thanh toán
                            _context.Update(donHang);
                            await _context.SaveChangesAsync();
                        }

                        TempData["Success"] = "Thanh toán qua VNPAY thành công!";
                        return RedirectToAction("Success");
                    }
                    else
                    {
                        // Các mã khác 00 là lỗi (Khách hủy giao dịch, không đủ tiền...)
                        TempData["Error"] = $"Thanh toán thất bại hoặc đã bị hủy (Mã lỗi: {vnp_ResponseCode}).";

                        // Nếu muốn, bạn có thể tự động đổi trạng thái đơn hàng thành "Đã hủy" ở đây

                        return RedirectToAction("Index", "Cart");
                    }
                }
                else
                {
                    TempData["Error"] = "Có lỗi xảy ra: Chữ ký bảo mật không hợp lệ!";
                    return RedirectToAction("Index", "Cart");
                }
            }

            // Nếu không có dữ liệu gì thì đá về trang chủ
            return RedirectToAction("Index", "Home");
        }
    }
}