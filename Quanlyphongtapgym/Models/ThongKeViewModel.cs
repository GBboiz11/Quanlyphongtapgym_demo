using Quanlyphongtapgym.Data;
using System;

namespace Quanlyphongtapgym.Models
{
    public class ThongKeViewModel
    {
        // 1. Học viên đang hoạt động
        public int TongHocVienDangHoatDong { get; set; }

        // 2. Hợp đồng còn hiệu lực
        public int TongHopDongConHieuLuc { get; set; }

        // 3. Doanh thu gói tập trong tháng hiện tại
        public decimal DoanhThuGoiTapThangNay { get; set; }

        // 4. Doanh thu bán sản phẩm trong tháng hiện tại
        public decimal DoanhThuSanPhamThangNay { get; set; }

        // 5. Lượt check-in hôm nay
        public int LuotCheckInHomNay { get; set; }

        // Khoảng thời gian đang thống kê
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }

        public List<HopDongGoiTap> HopDongGanDay { get; set; } = new();
    }
}
