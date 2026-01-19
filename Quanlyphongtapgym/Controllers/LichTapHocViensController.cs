using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Quanlyphongtapgym.Data;

namespace Quanlyphongtapgym.Controllers
{
    public class LichTapHocViensController : Controller
    {
        private readonly QuanlyphonggymContext _context;

        public LichTapHocViensController(QuanlyphonggymContext context)
        {
            _context = context;
        }

        // GET: LichTapHocViens/Create
        public IActionResult Create(int maHopDong)
        {
            // Gán sẵn mã hợp đồng cho model
            var model = new LichTapHocVien
            {
                MaHopDong = maHopDong,
                NgayTap = DateOnly.FromDateTime(DateTime.Today)
            };

            // Nếu muốn show dropdown hợp đồng:
            ViewData["MaHopDong"] = new SelectList(
                _context.HopDongGoiTaps,
                "MaHopDong",
                "MaHopDong",
                maHopDong
            );

            return View(model);
        }

        // POST: LichTapHocViens/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("MaHopDong,NgayTap,GioBatDau,GioKetThuc,GhiChu")] LichTapHocVien lich)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lich);
                await _context.SaveChangesAsync();

                // Sau khi tạo lịch xong quay lại chi tiết hợp đồng
                return RedirectToAction("Details", "HopDongGoiTaps",
                    new { id = lich.MaHopDong });
            }

            ViewData["MaHopDong"] = new SelectList(
                _context.HopDongGoiTaps,
                "MaHopDong",
                "MaHopDong",
                lich.MaHopDong
            );

            return View(lich);
        }
    }
}
