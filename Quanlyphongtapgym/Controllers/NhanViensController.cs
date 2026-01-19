using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Quanlyphongtapgym.Data;
using Quanlyphongtapgym.ViewModels;

namespace Quanlyphongtapgym.Controllers
{
    public class NhanViensController : Controller
    {
        private readonly QuanlyphonggymContext _context;

        public NhanViensController(QuanlyphonggymContext context)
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

            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);
            var timeNow = now.TimeOfDay;   // dùng TimeOnly cho tiện so sánh

            // Lấy lịch + ca hôm nay
            var lichHomNay = await _context.LichLamViecNhanViens
                .Include(l => l.MaCaNavigation)
                .Where(l => l.NgayLam == today)
                .ToListAsync();

            var nhanViens = await _context.NhanViens.ToListAsync();

            var model = nhanViens.Select(nv =>
            {
                var lich = lichHomNay.FirstOrDefault(l => l.MaNhanVien == nv.MaNhanVien);

                string trangThai = "Vắng";

                if (lich?.MaCaNavigation != null)
                {
                    var start = lich.MaCaNavigation.GioBatDau;   // TimeOnly
                    var end = lich.MaCaNavigation.GioKetThuc;  // TimeOnly

                    // Ca bình thường trong ngày
                    if (end > start && timeNow >= start && timeNow <= end)
                    {
                        trangThai = "Đang làm";
                    }
                    // Ca qua đêm (vd 20:00 -> 01:00)
                    else if (end < start &&
                             (timeNow >= start || timeNow <= end))
                    {
                        trangThai = "Đang làm";
                    }
                }

                return new NhanVienTrangThaiViewModel
                {
                    NhanVien = nv,
                    TrangThaiHienTai = trangThai
                };
            }).ToList();

            return View(model);
        }


        // GET: NhanViens/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
                return NotFound();

            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);
            var timeNow = now.TimeOfDay;

            var nhanVien = await _context.NhanViens
                .Include(n => n.LichLamViecNhanViens)
                    .ThenInclude(l => l.MaCaNavigation)
                .FirstOrDefaultAsync(n => n.MaNhanVien == id);

            if (nhanVien == null)
                return NotFound();

            // tìm lịch hôm nay
            var lichHomNay = nhanVien.LichLamViecNhanViens
                .FirstOrDefault(l => l.NgayLam == today);

            string trangThai = "Vắng";

            if (lichHomNay?.MaCaNavigation != null)
            {
                var start = lichHomNay.MaCaNavigation.GioBatDau;
                var end = lichHomNay.MaCaNavigation.GioKetThuc;

                if (end > start && timeNow >= start && timeNow <= end)
                {
                    trangThai = "Đang làm";
                }
                else if (end < start &&
                         (timeNow >= start || timeNow <= end))
                {
                    trangThai = "Đang làm";
                }
            }

            // Ghi đè tạm để view dùng
            nhanVien.TrangThai = trangThai;

            return View(nhanVien);
        }


        // GET: NhanViens/Create
        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            return View();
        }

        // POST: NhanViens/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("HoTen,SoDienThoai,Email,ChucVu")] NhanVien nhanVien)
        {
            // Gán giá trị hệ thống trước
            nhanVien.TrangThai = "Đang làm";
            nhanVien.NgayTao = DateTime.Now;

            // Xoá lỗi validate cũ cho 2 field này (vì form không có input)
            ModelState.Remove("TrangThai");
            ModelState.Remove("NgayTao");

            if (ModelState.IsValid)
            {
                _context.Add(nhanVien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Nếu còn lỗi gì khác (ví dụ Email không đúng định dạng) thì quay lại view
            return View(nhanVien);
        }

        // GET: NhanViens/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var nhanVien = await _context.NhanViens.FindAsync(id);
            if (nhanVien == null)
            {
                return NotFound();
            }
            return View(nhanVien);
        }

        // POST: NhanViens/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaNhanVien,HoTen,SoDienThoai,Email,ChucVu,TrangThai,NgayTao")] NhanVien nhanVien)
        {
            if (id != nhanVien.MaNhanVien)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nhanVien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NhanVienExists(nhanVien.MaNhanVien))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(nhanVien);
        }

        // GET: NhanViens/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var nhanVien = await _context.NhanViens
                .FirstOrDefaultAsync(m => m.MaNhanVien == id);
            if (nhanVien == null)
            {
                return NotFound();
            }

            return View(nhanVien);
        }

        // POST: NhanViens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nhanVien = await _context.NhanViens.FindAsync(id);
            if (nhanVien != null)
            {
                _context.NhanViens.Remove(nhanVien);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NhanVienExists(int id)
        {
            return _context.NhanViens.Any(e => e.MaNhanVien == id);
        }
    }
}
