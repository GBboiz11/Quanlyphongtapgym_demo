using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Quanlyphongtapgym.Data;
using Microsoft.AspNetCore.Http;

namespace Quanlyphongtapgym.Controllers
{
    public class HocViensController : Controller
    {
        private readonly QuanlyphonggymContext _context;

        public HocViensController(QuanlyphonggymContext context)
        {
            _context = context;
        }
        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("Role") != null;
        }
        // GET: HocViens
        public async Task<IActionResult> Index(string search)
        {
            if (!IsLoggedIn())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var query = _context.HocViens.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(h => h.HoTen.Contains(search)
                                      || h.SoDienThoai.Contains(search)
                                      || h.MaThe.Contains(search));
            }

            return View(await query.ToListAsync());
        }

        // GET: HocViens/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var hocVien = await _context.HocViens
                .FirstOrDefaultAsync(m => m.MaHocVien == id);
            if (hocVien == null)
            {
                return NotFound();
            }

            return View(hocVien);
        }

        // GET: HocViens/Create
        public IActionResult Create()
        {
            if (!IsLoggedIn())
                return RedirectToAction("DangNhap", "TaiKhoan");
            return View();
        }

        // POST: HocViens/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    [Bind("HoTen,GioiTinh,NgaySinh,SoDienThoai,Email,DiaChi")] HocVien hocVien)
        {
            // Gán các giá trị hệ thống
            hocVien.TrangThai = "Đang hoạt động";
            hocVien.NgayTao = DateTime.Now;

            // SINH MÃ THẺ TỰ ĐỘNG: HV + số thứ tự 3 chữ số
            // Lấy MaHocVien lớn nhất hiện có (nếu chưa ai thì 0)
            var lastId = await _context.HocViens
                .MaxAsync(h => (int?)h.MaHocVien) ?? 0;

            var nextNumber = lastId + 1;              // 1, 2, 3, ...
            hocVien.MaThe = $"HV{nextNumber:D3}";     // HV001, HV002, ...

            // Xoá validate cho các field không có trên form
            ModelState.Remove("TrangThai");
            ModelState.Remove("NgayTao");
            ModelState.Remove("MaThe");

            if (ModelState.IsValid)
            {
                _context.Add(hocVien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(hocVien);
        }

        // GET: HocViens/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var hocVien = await _context.HocViens.FindAsync(id);
            if (hocVien == null)
            {
                return NotFound();
            }
            return View(hocVien);
        }

        // POST: HocViens/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaHocVien,HoTen,GioiTinh,NgaySinh,SoDienThoai,Email,DiaChi,MaThe,TrangThai,NgayTao")] HocVien hocVien)
        {
            if (id != hocVien.MaHocVien)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hocVien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HocVienExists(hocVien.MaHocVien))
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
            return View(hocVien);
        }

        // GET: HocViens/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("DangNhap", "TaiKhoan");
            if (id == null)
            {
                return NotFound();
            }

            var hocVien = await _context.HocViens
                .FirstOrDefaultAsync(m => m.MaHocVien == id);
            if (hocVien == null)
            {
                return NotFound();
            }

            return View(hocVien);
        }

        // POST: HocViens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hocVien = await _context.HocViens.FindAsync(id);
            if (hocVien != null)
            {
                _context.HocViens.Remove(hocVien);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HocVienExists(int id)
        {
            return _context.HocViens.Any(e => e.MaHocVien == id);
        }
    }
}
