using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quanlyphongtapgym.Data;
using Quanlyphongtapgym.Models;


namespace Quanlyphongtapgym.Controllers
{
    public class ThongKeController : Controller
    {
        private readonly QuanlyphonggymContext _context;

        public ThongKeController(QuanlyphonggymContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var today = DateTime.Today;

            // Tháng hiện tại
            var startMonth = new DateTime(today.Year, today.Month, 1);
            var endMonth = startMonth.AddMonths(1); // đầu tháng sau

            var startMonthDateOnly = DateOnly.FromDateTime(startMonth);
            var endMonthDateOnly = DateOnly.FromDateTime(endMonth);
            var todayDateOnly = DateOnly.FromDateTime(today);

            var model = new ThongKeViewModel();

            // 1. Số học viên đang hoạt động
            model.TongHocVienDangHoatDong = await _context.HocViens
                .AsNoTracking()
                .CountAsync(h => h.TrangThai == "Đang hoạt động");

            // 2. Số hợp đồng còn hiệu lực
            model.TongHopDongConHieuLuc = await _context.HopDongGoiTaps
                .AsNoTracking()
                .CountAsync(h =>
                    h.TrangThai == "Đang hoạt động" &&
                    h.NgayBatDau <= todayDateOnly &&
                    h.NgayKetThuc >= todayDateOnly);

            // 3. Doanh thu gói tập trong tháng (theo NgayBatDau)
            model.DoanhThuGoiTapThangNay = await _context.HopDongGoiTaps
                .AsNoTracking()
                .Where(h =>
                    h.NgayBatDau >= startMonthDateOnly &&
                    h.NgayBatDau < endMonthDateOnly)
                .SumAsync(h => (decimal?)h.TongTien) ?? 0m;

            // 4. Doanh thu bán sản phẩm trong tháng (theo NgayLap hóa đơn)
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

            // Khoảng thời gian đang thống kê (để hiển thị trên view)
            model.TuNgay = startMonth;
            model.DenNgay = endMonth.AddDays(-1); // ngày cuối tháng

            return View(model);
        }
    }
}
