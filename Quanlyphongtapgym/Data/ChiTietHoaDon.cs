using System;
using System.Collections.Generic;

namespace Quanlyphongtapgym.Data;

public partial class ChiTietHoaDon
{
    public int MaChiTiet { get; set; }

    public int MaHoaDon { get; set; }

    public int MaSanPham { get; set; }

    public int SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public decimal? ThanhTien { get; set; }

    public virtual HoaDon MaHoaDonNavigation { get; set; } = null!;

    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
