using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Quanlyphongtapgym.Data;

namespace Quanlyphongtapgym.Controllers
{
    public class LichLamViecNhanViensController : Controller
    {
        private readonly QuanlyphonggymContext _context;

        public LichLamViecNhanViensController(QuanlyphonggymContext context)
        {
            _context = context;
        }
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // GET: LichLamViecNhanViens
        public async Task<IActionResult> Index(int? maNhanVien, DateOnly? ngay)
        {
            var query = _context.LichLamViecNhanViens
                .Include(l => l.MaNhanVienNavigation)
                .AsQueryable();
            var lich = _context.LichLamViecNhanViens
                .Include(l => l.MaNhanVienNavigation);

            if (maNhanVien.HasValue)
                query = query.Where(l => l.MaNhanVien == maNhanVien.Value);

            if (ngay.HasValue)
                query = query.Where(l => l.NgayLam == ngay.Value);

            ViewData["MaNhanVien"] = new SelectList(_context.NhanViens, "MaNhanVien", "HoTen", maNhanVien);

            return View(await query.ToListAsync());
        }

        // GET: LichLamViecNhanViens/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lichLamViecNhanVien = await _context.LichLamViecNhanViens
                .Include(l => l.MaNhanVienNavigation)
                .FirstOrDefaultAsync(m => m.MaLich == id);
            if (lichLamViecNhanVien == null)
            {
                return NotFound();
            }

            return View(lichLamViecNhanVien);
        }

        // GET: LichLamViecNhanViens/Create
        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            ViewData["MaNhanVien"] = new SelectList(_context.NhanViens, "MaNhanVien", "HoTen");
            ViewData["MaCa"] = new SelectList(_context.CaLams, "MaCa", "TenCa");

            var model = new LichLamViecNhanVien
            {
                NgayLam = DateOnly.FromDateTime(DateTime.Today)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
        [Bind("MaNhanVien,NgayLam,MaCa,GhiChu")] LichLamViecNhanVien lich)
            {
                if (!IsAdmin())
                    return RedirectToAction("DangNhap", "TaiKhoan");

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Add(lich);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception ex)
                    {
                        // Đẩy thông báo lỗi DB ra màn hình
                        ModelState.AddModelError(string.Empty, "Lỗi khi lưu CSDL: " + ex.Message);
                    }
                }

                // Nếu tới đây là có lỗi -> load lại dropdown và trả view
                ViewData["MaNhanVien"] = new SelectList(_context.NhanViens, "MaNhanVien", "HoTen", lich.MaNhanVien);
                ViewData["MaCa"] = new SelectList(_context.CaLams, "MaCa", "TenCa", lich.MaCa);

                return View(lich);
            }

        // GET: LichLamViecNhanViens/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var lichLamViecNhanVien = await _context.LichLamViecNhanViens.FindAsync(id);
            if (lichLamViecNhanVien == null)
            {
                return NotFound();
            }
            ViewData["MaNhanVien"] = new SelectList(_context.NhanViens, "MaNhanVien", "MaNhanVien", lichLamViecNhanVien.MaNhanVien);
            return View(lichLamViecNhanVien);
        }

        // POST: LichLamViecNhanViens/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaLich,MaNhanVien,NgayLam,CaLam,GhiChu")] LichLamViecNhanVien lichLamViecNhanVien)
        {
            if (id != lichLamViecNhanVien.MaLich)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lichLamViecNhanVien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LichLamViecNhanVienExists(lichLamViecNhanVien.MaLich))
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
            ViewData["MaNhanVien"] = new SelectList(_context.NhanViens, "MaNhanVien", "MaNhanVien", lichLamViecNhanVien.MaNhanVien);
            return View(lichLamViecNhanVien);
        }

        // GET: LichLamViecNhanViens/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var lichLamViecNhanVien = await _context.LichLamViecNhanViens
                .Include(l => l.MaNhanVienNavigation)
                .FirstOrDefaultAsync(m => m.MaLich == id);
            if (lichLamViecNhanVien == null)
            {
                return NotFound();
            }

            return View(lichLamViecNhanVien);
        }

        // POST: LichLamViecNhanViens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var lichLamViecNhanVien = await _context.LichLamViecNhanViens.FindAsync(id);
            if (lichLamViecNhanVien != null)
            {
                _context.LichLamViecNhanViens.Remove(lichLamViecNhanVien);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LichLamViecNhanVienExists(int id)
        {
            return _context.LichLamViecNhanViens.Any(e => e.MaLich == id);
        }
    }
}
