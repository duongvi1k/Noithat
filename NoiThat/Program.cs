using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using NoiThat.Models;
using NoiThat.Models.Data;
var builder = WebApplication.CreateBuilder(args);

// 1. THÊM DÒNG NÀY: Đăng ký AppDbContext vào hệ thống
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Đường dẫn tới trang đăng nhập
        options.AccessDeniedPath = "/Account/AccessDenied"; // Đường dẫn khi bị từ chối quyền
        options.ExpireTimeSpan = TimeSpan.FromDays(30); // Giữ đăng nhập 30 ngày
    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Để sử dụng các file css, js, hình ảnh trong wwwroot
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

// Đoạn này nếu phiên bản .NET mới của bạn có sẵn MapStaticAssets thì cứ giữ nguyên
app.MapStaticAssets();

// --- HOÀN THIỆN BƯỚC 4 TẠI ĐÂY ---

// 1. Thêm cấu hình Route cho Area (Phải đặt TRÊN route mặc định)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Admin}/{action=Index}/{id?}")
    .WithStaticAssets(); // Giữ WithStaticAssets để đồng bộ với .NET mới

// 2. Route mặc định ban đầu của bạn (Giữ nguyên)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();