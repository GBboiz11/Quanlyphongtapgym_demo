using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quanlyphongtapgym.Data;

namespace Quanlyphongtapgym.Controllers
{
    public class DiemDanhController : Controller
    {
        private readonly QuanlyphonggymContext _context;

        public DiemDanhController(QuanlyphonggymContext context)
        {
            _context = context;
        }

        private bool IsNhanVien()
        {
            // cho phép cả Admin và User (nhân viên lễ tân) điểm danh
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin" || role == "User";
        }

        // GET: /DiemDanh
        public async Task<IActionResult> Index()
        {
            if (!IsNhanVien())
                return RedirectToAction("DangNhap", "TaiKhoan");

            // Lấy 20 lượt check-in gần nhất để hiển thị
            var logs = await _context.LichSuRaVaos
                .Include(l => l.MaHocVienNavigation)
                .OrderByDescending(l => l.ThoiGianVao)
                .Take(20)
                .ToListAsync();

            return View(logs);
        }

        // POST: /DiemDanh/CheckIn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(string maThe)
        {
            if (!IsNhanVien())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (string.IsNullOrWhiteSpace(maThe))
            {
                TempData["Error"] = "Vui lòng quét thẻ hoặc nhập mã thẻ.";
                return RedirectToAction(nameof(Index));
            }

            maThe = maThe.Trim();

            // 1. Tìm học viên theo mã thẻ
            var hv = await _context.HocViens
                .Include(h => h.HopDongGoiTaps)
                .FirstOrDefaultAsync(h => h.MaThe == maThe);

            if (hv == null)
            {
                TempData["Error"] = $"Không tìm thấy học viên với mã thẻ: {maThe}.";
                return RedirectToAction(nameof(Index));
            }

            var today = DateOnly.FromDateTime(DateTime.Today);

            // 2. Kiểm tra có hợp đồng đang hoạt động không
            var hdHoatDong = hv.HopDongGoiTaps
                .FirstOrDefault(h =>
                    h.TrangThai == "Đang hoạt động" &&
                    h.NgayBatDau <= today &&
                    h.NgayKetThuc >= today);

            if (hdHoatDong == null)
            {
                TempData["Error"] =
                    $"Học viên {hv.HoTen} hiện không có gói tập đang hoạt động hoặc đã hết hạn.";
                return RedirectToAction(nameof(Index));
            }

            // 3. Lưu lịch sử ra/vào
            var log = new LichSuRaVao
            {
                MaHocVien = hv.MaHocVien,
                ThoiGianVao = DateTime.Now
                // có thể thêm MaHopDong = hdHoatDong.MaHopDong nếu có cột
            };

            _context.LichSuRaVaos.Add(log);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"Check-in thành công: {hv.HoTen} - {DateTime.Now:HH:mm:ss}.";

            return RedirectToAction(nameof(Index));
        }
    }
}
