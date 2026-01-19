using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Quanlyphongtapgym.Controllers
{
    public class TaiKhoanController : Controller
    {
        [HttpGet]
        public IActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangNhap(string tenDangNhap, string matKhau)
        {
            // Có thể clear trước cho chắc
            HttpContext.Session.Clear();

            // Demo: hard-code tài khoản
            if (tenDangNhap == "admin" && matKhau == "123")
            {
                HttpContext.Session.SetString("Role", "Admin");
                HttpContext.Session.SetString("UserName", "Admin");

                // Admin -> Dashboard
                return RedirectToAction("AdminDashboard", "Home");
            }

            if (tenDangNhap == "user" && matKhau == "123")
            {
                HttpContext.Session.SetString("Role", "User");
                HttpContext.Session.SetString("UserName", "User");

                // User -> trang đơn giản chỉ có 2 nút Học viên & Điểm danh
                return RedirectToAction("UserHome", "Home");
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng.";
            return View();
        }

        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("DangNhap");
        }
    }
}
