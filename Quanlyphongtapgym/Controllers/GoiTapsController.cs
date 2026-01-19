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
    public class GoiTapsController : Controller
    {
        private readonly QuanlyphonggymContext _context;

        public GoiTapsController(QuanlyphonggymContext context)
        {
            _context = context;
        }
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // GET: GoiTaps
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            return View(await _context.GoiTaps.ToListAsync());
        }

        // GET: GoiTaps/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var goiTap = await _context.GoiTaps
                .FirstOrDefaultAsync(m => m.MaGoiTap == id);
            if (goiTap == null)
            {
                return NotFound();
            }

            return View(goiTap);
        }

        // GET: GoiTaps/Create
        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            return View();
        }

        // POST: GoiTaps/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenGoiTap,SoNgay,DonGia,MoTa")] GoiTap goiTap)
        {
            goiTap.DangSuDung = true;
            goiTap.NgayTao = DateTime.Now;

            ModelState.Remove("DangSuDung");
            ModelState.Remove("NgayTao");

            if (ModelState.IsValid)
            {
                _context.Add(goiTap);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(goiTap);
        }

        // GET: GoiTaps/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var goiTap = await _context.GoiTaps.FindAsync(id);
            if (goiTap == null)
            {
                return NotFound();
            }
            return View(goiTap);
        }

        // POST: GoiTaps/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaGoiTap,TenGoiTap,SoNgay,DonGia,MoTa,DangSuDung,NgayTao")] GoiTap goiTap)
        {
            if (id != goiTap.MaGoiTap)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(goiTap);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GoiTapExists(goiTap.MaGoiTap))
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
            return View(goiTap);
        }

        // GET: GoiTaps/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var goiTap = await _context.GoiTaps
                .FirstOrDefaultAsync(m => m.MaGoiTap == id);
            if (goiTap == null)
            {
                return NotFound();
            }

            return View(goiTap);
        }

        // POST: GoiTaps/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var goiTap = await _context.GoiTaps.FindAsync(id);
            if (goiTap != null)
            {
                _context.GoiTaps.Remove(goiTap);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GoiTapExists(int id)
        {
            return _context.GoiTaps.Any(e => e.MaGoiTap == id);
        }
    }
}
