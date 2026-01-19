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
    public class HopDongGoiTapsController : Controller
    {
        private readonly QuanlyphonggymContext _context;

        public HopDongGoiTapsController(QuanlyphonggymContext context)
        {
            _context = context;
        }
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // GET: HopDongGoiTaps
        public async Task<IActionResult> Index(string search, string trangThai)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var today = DateOnly.FromDateTime(DateTime.Today);

            // Cập nhật các hợp đồng đã hết hạn
            var expired = await _context.HopDongGoiTaps
                .Where(h => h.TrangThai == "Đang hoạt động" && h.NgayKetThuc < today)
                .ToListAsync();

            foreach (var h in expired)
            {
                h.TrangThai = "Hết hạn";
            }
            if (expired.Count > 0)
            {
                await _context.SaveChangesAsync();
            }

            // Phần lọc như bạn đã làm
            var query = _context.HopDongGoiTaps
                .Include(h => h.MaGoiTapNavigation)
                .Include(h => h.MaHocVienNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(h =>
                    h.MaHocVienNavigation.HoTen.Contains(search) ||
                    h.MaHocVienNavigation.MaThe.Contains(search));
            }
            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                query = query.Where(h => h.TrangThai == trangThai);
            }

            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;

            return View(await query.ToListAsync());
        }


        // GET: HopDongGoiTaps/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var hopDongGoiTap = await _context.HopDongGoiTaps
                .Include(h => h.MaGoiTapNavigation)
                .Include(h => h.MaHocVienNavigation)
                .Include(h => h.MaKhuyenMaiNavigation)
                .Include(h => h.NguoiTaoNavigation)
                .Include(h => h.LichTapHocViens)
                .FirstOrDefaultAsync(m => m.MaHopDong == id);
            if (hopDongGoiTap == null)
            {
                return NotFound();
            }

            return View(hopDongGoiTap);
        }

        // GET: HopDongGoiTaps/InHopDong/5
        public async Task<IActionResult> InHopDong(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var hopDong = await _context.HopDongGoiTaps
                .Include(h => h.MaHocVienNavigation)
                .Include(h => h.MaGoiTapNavigation)
                .Include(h => h.MaKhuyenMaiNavigation)
                .FirstOrDefaultAsync(h => h.MaHopDong == id);

            if (hopDong == null)
                return NotFound();

            // Trả về view InHopDong với model là HopDongGoiTap
            return View(hopDong);
        }

        // POST: HopDongGoiTaps/Cancel/5  (Hủy hợp đồng)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var hd = await _context.HopDongGoiTaps.FindAsync(id);
            if (hd == null) return NotFound();

            hd.TrangThai = "Đã hủy";
            await _context.SaveChangesAsync();

            // quay lại trang chi tiết hợp đồng
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: HopDongGoiTaps/Renew/5  (Gia hạn – tạo hợp đồng mới dựa trên hợp đồng cũ)
        public async Task<IActionResult> Renew(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var old = await _context.HopDongGoiTaps
                .Include(h => h.MaGoiTapNavigation)
                .FirstOrDefaultAsync(h => h.MaHopDong == id);

            if (old == null) return NotFound();

            // Gợi ý: tạo model mới giống hợp đồng cũ
            var newHd = new HopDongGoiTap
            {
                MaHocVien = old.MaHocVien,
                MaGoiTap = old.MaGoiTap,
                MaKhuyenMai = old.MaKhuyenMai,
                TrangThai = "Đang hoạt động"
            };

            // Gán lại ngày + tính lại thời hạn theo gói tập
            var goiTap = await _context.GoiTaps
                .FirstOrDefaultAsync(g => g.MaGoiTap == old.MaGoiTap);

            var today = DateOnly.FromDateTime(DateTime.Today);
            newHd.NgayBatDau = today;
            if (goiTap != null)
                newHd.NgayKetThuc = today.AddDays(goiTap.SoNgay);

            // Dùng lại view Create cho đỡ phải tạo view mới
            ViewData["MaHocVien"] = new SelectList(_context.HocViens, "MaHocVien", "HoTen", newHd.MaHocVien);
            ViewData["MaGoiTap"] = new SelectList(_context.GoiTaps, "MaGoiTap", "TenGoiTap", newHd.MaGoiTap);
            ViewData["MaKhuyenMai"] = new SelectList(_context.KhuyenMais, "MaKhuyenMai", "TenKhuyenMai", newHd.MaKhuyenMai);

            return View("Create", newHd); // render lại view Create với dữ liệu đã fill
        }

        // GET: HopDongGoiTaps/Create
        [HttpGet]
        public IActionResult Create(int? maHocVien)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            // Ví dụ nếu bạn muốn pre-select học viên:
            ViewData["MaHocVien"] = new SelectList(
                _context.HocViens, "MaHocVien", "HoTen", maHocVien);

            ViewData["MaGoiTap"] = new SelectList(_context.GoiTaps, "MaGoiTap", "TenGoiTap");
            ViewData["MaKhuyenMai"] = new SelectList(_context.KhuyenMais, "MaKhuyenMai", "TenKhuyenMai");

            return View();
        }

        // POST: HopDongGoiTaps/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int MaHocVien, int MaGoiTap, int? MaKhuyenMai)
        {
            // Tạo đối tượng hợp đồng mới
            var hopDong = new HopDongGoiTap
            {
                MaHocVien = MaHocVien,
                MaGoiTap = MaGoiTap,
                MaKhuyenMai = MaKhuyenMai
            };

            // 1. Lấy gói tập
            var goiTap = await _context.GoiTaps
                .FirstOrDefaultAsync(g => g.MaGoiTap == hopDong.MaGoiTap);

            if (goiTap == null)
            {
                ModelState.AddModelError(string.Empty, "Không tìm thấy gói tập.");
            }
            else
            {
                // 2. Lấy khuyến mãi (nếu có)
                KhuyenMai? km = null;
                if (hopDong.MaKhuyenMai.HasValue)
                {
                    km = await _context.KhuyenMais
                        .FirstOrDefaultAsync(k => k.MaKhuyenMai == hopDong.MaKhuyenMai.Value);
                }

                // 3. Gán ngày bắt đầu / kết thúc
                // Nếu property là DateOnly:
                hopDong.NgayBatDau = DateOnly.FromDateTime(DateTime.Today);
                hopDong.NgayKetThuc = hopDong.NgayBatDau.AddDays(goiTap.SoNgay);

                // Nếu 2 dòng trên báo lỗi vì NgayBatDau là DateTime,
                // đổi thành:
                // hopDong.NgayBatDau = DateTime.Today;
                // hopDong.NgayKetThuc = hopDong.NgayBatDau.AddDays(goiTap.SoNgay);

                // 4. Tính tiền
                decimal giaGoc = goiTap.DonGia;
                decimal tienGiam = 0;

                if (km != null)
                {
                    if (km.PhanTramGiam.HasValue)
                        tienGiam += giaGoc * km.PhanTramGiam.Value / 100m;

                    if (km.SoTienGiam.HasValue)
                        tienGiam += km.SoTienGiam.Value;
                }

                hopDong.TongTien = Math.Max(0, giaGoc - tienGiam);
                hopDong.TrangThai = "Đang hoạt động";
                hopDong.NgayTao = DateTime.Now;
                hopDong.NguoiTao = 1; // tạm gán nhân viên có mã 1

                _context.Add(hopDong);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Nếu tới đây tức là có lỗi (ví dụ không tìm được gói tập) -> nạp lại dropdown
            ViewData["MaHocVien"] = new SelectList(_context.HocViens, "MaHocVien", "HoTen", hopDong.MaHocVien);
            ViewData["MaGoiTap"] = new SelectList(_context.GoiTaps, "MaGoiTap", "TenGoiTap", hopDong.MaGoiTap);
            ViewData["MaKhuyenMai"] = new SelectList(_context.KhuyenMais, "MaKhuyenMai", "TenKhuyenMai", hopDong.MaKhuyenMai);

            return View(hopDong);
        }
        public async Task<IActionResult> GiaHan(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var old = await _context.HopDongGoiTaps
                .Include(h => h.MaGoiTapNavigation)
                .FirstOrDefaultAsync(h => h.MaHopDong == id);

            if (old == null)
                return NotFound();

            var newHD = new HopDongGoiTap
            {
                MaHocVien = old.MaHocVien,
                MaGoiTap = old.MaGoiTap,
                MaKhuyenMai = old.MaKhuyenMai,
                NgayBatDau = DateOnly.FromDateTime(DateTime.Today),
                NgayKetThuc = DateOnly.FromDateTime(DateTime.Today)
                                .AddDays(old.MaGoiTapNavigation.SoNgay),
                TongTien = old.MaGoiTapNavigation.DonGia, // hoặc tính lại như Create
                TrangThai = "Đang hoạt động",
                NgayTao = DateTime.Now,
                NguoiTao = 1 // sau này có thể lấy từ Session
            };

            _context.HopDongGoiTaps.Add(newHD);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> HuyHopDong(int id)
        {
            if (!IsAdmin()) return RedirectToAction("DangNhap", "TaiKhoan");

            var hd = await _context.HopDongGoiTaps.FindAsync(id);
            if (hd == null) return NotFound();

            hd.TrangThai = "Đã hủy";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: HopDongGoiTaps/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var hopDongGoiTap = await _context.HopDongGoiTaps.FindAsync(id);
            if (hopDongGoiTap == null)
            {
                return NotFound();
            }
            ViewData["MaGoiTap"] = new SelectList(_context.GoiTaps, "MaGoiTap", "MaGoiTap", hopDongGoiTap.MaGoiTap);
            ViewData["MaHocVien"] = new SelectList(_context.HocViens, "MaHocVien", "MaHocVien", hopDongGoiTap.MaHocVien);
            ViewData["MaKhuyenMai"] = new SelectList(_context.KhuyenMais, "MaKhuyenMai", "MaKhuyenMai", hopDongGoiTap.MaKhuyenMai);
            ViewData["NguoiTao"] = new SelectList(_context.NhanViens, "MaNhanVien", "MaNhanVien", hopDongGoiTap.NguoiTao);
            return View(hopDongGoiTap);
        }

        // POST: HopDongGoiTaps/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaHopDong,MaHocVien,MaGoiTap,MaKhuyenMai,NgayBatDau,NgayKetThuc,TongTien,TrangThai,NguoiTao,NgayTao")] HopDongGoiTap hopDongGoiTap)
        {
            if (id != hopDongGoiTap.MaHopDong)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hopDongGoiTap);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HopDongGoiTapExists(hopDongGoiTap.MaHopDong))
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
            ViewData["MaGoiTap"] = new SelectList(_context.GoiTaps, "MaGoiTap", "MaGoiTap", hopDongGoiTap.MaGoiTap);
            ViewData["MaHocVien"] = new SelectList(_context.HocViens, "MaHocVien", "MaHocVien", hopDongGoiTap.MaHocVien);
            ViewData["MaKhuyenMai"] = new SelectList(_context.KhuyenMais, "MaKhuyenMai", "MaKhuyenMai", hopDongGoiTap.MaKhuyenMai);
            ViewData["NguoiTao"] = new SelectList(_context.NhanViens, "MaNhanVien", "MaNhanVien", hopDongGoiTap.NguoiTao);
            return View(hopDongGoiTap);
        }

        // GET: HopDongGoiTaps/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (id == null)
            {
                return NotFound();
            }

            var hopDongGoiTap = await _context.HopDongGoiTaps
                .Include(h => h.MaGoiTapNavigation)
                .Include(h => h.MaHocVienNavigation)
                .Include(h => h.MaKhuyenMaiNavigation)
                .Include(h => h.NguoiTaoNavigation)
                .FirstOrDefaultAsync(m => m.MaHopDong == id);
            if (hopDongGoiTap == null)
            {
                return NotFound();
            }

            return View(hopDongGoiTap);
        }

        // POST: HopDongGoiTaps/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hopDongGoiTap = await _context.HopDongGoiTaps.FindAsync(id);
            if (hopDongGoiTap != null)
            {
                _context.HopDongGoiTaps.Remove(hopDongGoiTap);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HopDongGoiTapExists(int id)
        {
            return _context.HopDongGoiTaps.Any(e => e.MaHopDong == id);
        }
        // GET: HopDongGoiTaps/NangCap/5
        public async Task<IActionResult> NangCap(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var hd = await _context.HopDongGoiTaps
                .Include(h => h.MaGoiTapNavigation)
                .Include(h => h.MaHocVienNavigation)
                .FirstOrDefaultAsync(h => h.MaHopDong == id);

            if (hd == null) return NotFound();

            // Dropdown gói tập mới, khuyến mãi mới (nếu muốn)
            ViewData["MaGoiTap"] = new SelectList(
                _context.GoiTaps, "MaGoiTap", "TenGoiTap", hd.MaGoiTap);

            ViewData["MaKhuyenMai"] = new SelectList(
                _context.KhuyenMais, "MaKhuyenMai", "TenKhuyenMai", hd.MaKhuyenMai);

            return View(hd);   // dùng view riêng NangCap.cshtml
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NangCap(int id, int MaGoiTap, int? MaKhuyenMai)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var hd = await _context.HopDongGoiTaps
                .FirstOrDefaultAsync(h => h.MaHopDong == id);

            if (hd == null) return NotFound();

            // Đổi gói / khuyến mãi
            hd.MaGoiTap = MaGoiTap;
            hd.MaKhuyenMai = MaKhuyenMai;

            var goiTap = await _context.GoiTaps
                .FirstOrDefaultAsync(g => g.MaGoiTap == MaGoiTap);

            if (goiTap == null)
            {
                ModelState.AddModelError("", "Không tìm thấy gói tập mới.");
            }
            else
            {
                // Tính lại ngày bắt đầu – kết thúc từ hôm nay
                var today = DateOnly.FromDateTime(DateTime.Today);
                hd.NgayBatDau = today;
                hd.NgayKetThuc = today.AddDays(goiTap.SoNgay);

                // Tính lại tiền
                decimal giaGoc = goiTap.DonGia;
                decimal giam = 0;

                KhuyenMai? km = null;
                if (MaKhuyenMai.HasValue)
                {
                    km = await _context.KhuyenMais
                        .FirstOrDefaultAsync(k => k.MaKhuyenMai == MaKhuyenMai.Value);
                }

                if (km != null)
                {
                    if (km.PhanTramGiam.HasValue)
                        giam += giaGoc * km.PhanTramGiam.Value / 100m;
                    if (km.SoTienGiam.HasValue)
                        giam += km.SoTienGiam.Value;
                }

                hd.TongTien = Math.Max(0, giaGoc - giam);
                hd.TrangThai = "Đang hoạt động";

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id });
            }

            // Nếu có lỗi thì nạp lại dropdown và quay về view
            ViewData["MaGoiTap"] = new SelectList(
                _context.GoiTaps, "MaGoiTap", "TenGoiTap", MaGoiTap);
            ViewData["MaKhuyenMai"] = new SelectList(
                _context.KhuyenMais, "MaKhuyenMai", "TenKhuyenMai", MaKhuyenMai);

            return View(hd);
        }
        // GET: HopDongGoiTaps/ChuyenNhuong/5
        public async Task<IActionResult> ChuyenNhuong(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var hd = await _context.HopDongGoiTaps
                .Include(h => h.MaHocVienNavigation)
                .FirstOrDefaultAsync(h => h.MaHopDong == id);

            if (hd == null) return NotFound();

            ViewData["MaHocVienMoi"] = new SelectList(
                _context.HocViens, "MaHocVien", "HoTen", hd.MaHocVien);

            return View(hd);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChuyenNhuong(int id, int MaHocVienMoi)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var hd = await _context.HopDongGoiTaps.FindAsync(id);
            if (hd == null) return NotFound();

            hd.MaHocVien = MaHocVienMoi;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id });
        }
        // GET: HopDongGoiTaps/TaoLichTap?maHopDong=1
        [HttpGet]
        public IActionResult TaoLichTap(int? maHopDong)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            var hopDongs = _context.HopDongGoiTaps
                .Include(h => h.MaHocVienNavigation)
                .Where(h => h.TrangThai == "Đang hoạt động")
                .Select(h => new
                {
                    h.MaHopDong,
                    Ten = h.MaHocVienNavigation.HoTen + " - " + h.MaHopDong
                })
                .ToList();

            ViewData["MaHopDong"] = new SelectList(hopDongs, "MaHopDong", "Ten", maHopDong);

            var model = new LichTapHocVien
            {
                NgayTap = DateOnly.FromDateTime(DateTime.Today),
                GioBatDau = new TimeSpan(6, 0, 0),
                GioKetThuc = new TimeSpan(7, 0, 0)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoLichTap(
            [Bind("MaHopDong,NgayTap,GioBatDau,GioKetThuc,GhiChu")] LichTapHocVien lich)
        {
            if (!IsAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (lich.GioKetThuc <= lich.GioBatDau)
                ModelState.AddModelError("", "Giờ kết thúc phải lớn hơn giờ bắt đầu.");

            if (ModelState.IsValid)
            {
                _context.LichTapHocViens.Add(lich);
                await _context.SaveChangesAsync();

                return RedirectToAction("Details", "HopDongGoiTaps", new { id = lich.MaHopDong });
            }

            var hopDongs = _context.HopDongGoiTaps
                .Include(h => h.MaHocVienNavigation)
                .Where(h => h.TrangThai == "Đang hoạt động")
                .Select(h => new
                {
                    h.MaHopDong,
                    Ten = h.MaHocVienNavigation.HoTen + " - " + h.MaHopDong
                })
                .ToList();

            ViewData["MaHopDong"] = new SelectList(hopDongs, "MaHopDong", "Ten", lich.MaHopDong);
            return View(lich);
        }

    }
}
