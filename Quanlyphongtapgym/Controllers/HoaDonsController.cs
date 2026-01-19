using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Quanlyphongtapgym.Data;
using Rotativa.AspNetCore;

namespace Quanlyphongtapgym.Controllers
{
    public class HoaDonsController : Controller
    {
        private readonly QuanlyphonggymContext _context;

        public HoaDonsController(QuanlyphonggymContext context)
        {
            _context = context;
        }
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }
        public async Task<IActionResult> InHoaDon(int id)
        {
            var hoaDon = await _context.HoaDons
                .Include(h => h.MaHocVienNavigation)
                .Include(h => h.NguoiLapNavigation)
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .FirstOrDefaultAsync(h => h.MaHoaDon == id);

            if (hoaDon == null)
                return NotFound();

            return new ViewAsPdf("InHoaDon", hoaDon)
            {
                FileName = $"HoaDon_{hoaDon.MaHoaDon}.pdf"
            };
        }
        // GET: HoaDons
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var quanlyphonggymContext = _context.HoaDons.Include(h => h.MaHocVienNavigation).Include(h => h.NguoiLapNavigation);
            return View(await quanlyphonggymContext.ToListAsync());
        }

        // GET: HoaDons/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var hoaDon = await _context.HoaDons
                .Include(h => h.MaHocVienNavigation)
                .Include(h => h.NguoiLapNavigation)
                .FirstOrDefaultAsync(m => m.MaHoaDon == id);
            if (hoaDon == null)
            {
                return NotFound();
            }

            return View(hoaDon);
        }

        // GET: HoaDons/Create
        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            ViewData["MaHocVien"] = new SelectList(_context.HocViens, "MaHocVien", "HoTen");
            ViewData["NguoiLap"] = new SelectList(_context.NhanViens, "MaNhanVien", "HoTen");
            ViewData["MaSanPham"] = new SelectList(_context.SanPhams, "MaSanPham", "TenSanPham");
            return View();
        }

        // POST: HoaDons/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int? MaHocVien, int NguoiLap, int MaSanPham, int SoLuong)
        {
            if (SoLuong <= 0)
            {
                ModelState.AddModelError(nameof(SoLuong), "Số lượng phải lớn hơn 0.");
            }

            var sp = await _context.SanPhams.FindAsync(MaSanPham);
            if (sp == null)
            {
                ModelState.AddModelError(string.Empty, "Không tìm thấy sản phẩm.");
            }
            else if (sp.SoLuongTon < SoLuong)
            {
                ModelState.AddModelError(string.Empty, "Không đủ số lượng tồn kho.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["MaHocVien"] = new SelectList(_context.HocViens, "MaHocVien", "HoTen", MaHocVien);
                ViewData["NguoiLap"] = new SelectList(_context.NhanViens, "MaNhanVien", "HoTen", NguoiLap);
                ViewData["MaSanPham"] = new SelectList(_context.SanPhams, "MaSanPham", "TenSanPham", MaSanPham);
                return View();
            }

            // 1. Tính tiền
            decimal donGia = sp.DonGia;
            decimal thanhTien = donGia * SoLuong;

            // 2. Tạo hóa đơn
            var hd = new HoaDon
            {
                MaHocVien = MaHocVien,      // có thể null = khách lẻ
                NguoiLap = NguoiLap,
                NgayLap = DateTime.Now,
                TongTien = thanhTien
            };

            _context.HoaDons.Add(hd);
            await _context.SaveChangesAsync();   // để sinh MaHoaDon

            // 3. Tạo chi tiết hóa đơn
            var ct = new ChiTietHoaDon
            {
                MaHoaDon = hd.MaHoaDon,
                MaSanPham = MaSanPham,
                SoLuong = SoLuong,
                DonGia = donGia
            };

            _context.ChiTietHoaDons.Add(ct);

            // 4. Trừ tồn kho
            sp.SoLuongTon -= SoLuong;
            _context.SanPhams.Update(sp);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: HoaDons/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var hoaDon = await _context.HoaDons.FindAsync(id);
            if (hoaDon == null)
            {
                return NotFound();
            }
            ViewData["MaHocVien"] = new SelectList(_context.HocViens, "MaHocVien", "MaHocVien", hoaDon.MaHocVien);
            ViewData["NguoiLap"] = new SelectList(_context.NhanViens, "MaNhanVien", "MaNhanVien", hoaDon.NguoiLap);
            return View(hoaDon);
        }

        // POST: HoaDons/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaHoaDon,NgayLap,MaHocVien,TongTien,NguoiLap")] HoaDon hoaDon)
        {
            if (id != hoaDon.MaHoaDon)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hoaDon);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HoaDonExists(hoaDon.MaHoaDon))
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
            ViewData["MaHocVien"] = new SelectList(_context.HocViens, "MaHocVien", "MaHocVien", hoaDon.MaHocVien);
            ViewData["NguoiLap"] = new SelectList(_context.NhanViens, "MaNhanVien", "MaNhanVien", hoaDon.NguoiLap);
            return View(hoaDon);
        }

        // GET: HoaDons/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var hoaDon = await _context.HoaDons
                .Include(h => h.MaHocVienNavigation)
                .Include(h => h.NguoiLapNavigation)
                .FirstOrDefaultAsync(m => m.MaHoaDon == id);
            if (hoaDon == null)
            {
                return NotFound();
            }

            return View(hoaDon);
        }

        // POST: HoaDons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hoaDon = await _context.HoaDons.FindAsync(id);
            if (hoaDon != null)
            {
                _context.HoaDons.Remove(hoaDon);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HoaDonExists(int id)
        {
            return _context.HoaDons.Any(e => e.MaHoaDon == id);
        }
    }
}
