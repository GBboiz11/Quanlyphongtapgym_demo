using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Quanlyphongtapgym.Data;
using Quanlyphongtapgym.Models;

namespace Quanlyphongtapgym.Controllers
{
    public class HomeController : Controller
    {
        private readonly QuanlyphonggymContext _context;

        public HomeController(QuanlyphonggymContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }
        private bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("Role"));
        }
        // Trang admin dashboard
        public async Task<IActionResult> AdminDashboard()
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var today = DateTime.Today;

            var startMonth = new DateTime(today.Year, today.Month, 1);
            var endMonth = startMonth.AddMonths(1);

            var startMonthDateOnly = DateOnly.FromDateTime(startMonth);
            var endMonthDateOnly = DateOnly.FromDateTime(endMonth);
            var todayDateOnly = DateOnly.FromDateTime(today);

            var model = new ThongKeViewModel();

            // 1. Học viên đang hoạt động
            model.TongHocVienDangHoatDong = await _context.HocViens
                .AsNoTracking()
                .CountAsync(h => h.TrangThai == "Đang hoạt động");

            // 2. Hợp đồng còn hiệu lực
            model.TongHopDongConHieuLuc = await _context.HopDongGoiTaps
                .AsNoTracking()
                .CountAsync(h =>
                    h.TrangThai == "Đang hoạt động" &&
                    h.NgayBatDau <= todayDateOnly &&
                    h.NgayKetThuc >= todayDateOnly);

            // 3. Doanh thu gói tập tháng này
            model.DoanhThuGoiTapThangNay = await _context.HopDongGoiTaps
                .AsNoTracking()
                .Where(h =>
                    h.NgayBatDau >= startMonthDateOnly &&
                    h.NgayBatDau < endMonthDateOnly)
                .SumAsync(h => (decimal?)h.TongTien) ?? 0m;

            // 4. Doanh thu sản phẩm tháng này
            model.DoanhThuSanPhamThangNay = await _context.HoaDons
                .AsNoTracking()
                .Where(h =>
                    h.NgayLap >= startMonth &&
                    h.NgayLap < endMonth)
                .SumAsync(h => (decimal?)h.TongTien) ?? 0m;

            // 5. Lượt check-in hôm nay
            model.LuotCheckInHomNay = await _context.LichSuRaVaos
                .AsNoTracking()
                .CountAsync(l => l.ThoiGianVao.Date == today);

            model.TuNgay = startMonth;
            model.DenNgay = endMonth.AddDays(-1);

            model.HopDongGanDay = await _context.HopDongGoiTaps
            .Include(h => h.MaHocVienNavigation)
            .Include(h => h.MaGoiTapNavigation)
            .OrderByDescending(h => h.NgayTao)
            .Take(5)
            .ToListAsync();

            return View(model);  
        }
        // Trang đơn giản cho USER
        public IActionResult UserHome()
        {
            if (!IsLoggedIn())
                return RedirectToAction("DangNhap", "TaiKhoan");

            // Không dùng layout admin, chỉ dùng _Layout.cshtml bình thường
            return View();
        }

        // Trang Home thường
        public IActionResult Index()
        {
            // Nếu đã login là Admin -> nhảy sang dashboard
            if (IsAdmin())
                return RedirectToAction("AdminDashboard");

            // Nếu là user thường thì sang UserHome
            if (IsLoggedIn())
                return RedirectToAction("UserHome");

            // Chưa đăng nhập thì cho vào trang giới thiệu đơn giản
            return View();
        }
    }
}
