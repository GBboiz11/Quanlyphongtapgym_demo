using System;
using System.Collections.Generic;

namespace Quanlyphongtapgym.Data;

public partial class SanPham
{
    public int MaSanPham { get; set; }

    public string TenSanPham { get; set; } = null!;

    public decimal DonGia { get; set; }

    public int SoLuongTon { get; set; }

    public bool DangKinhDoanh { get; set; }

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
}
