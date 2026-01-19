using System;
using System.Collections.Generic;

namespace Quanlyphongtapgym.Data;

public partial class KhuyenMai
{
    public int MaKhuyenMai { get; set; }

    public string TenKhuyenMai { get; set; } = null!;

    public decimal? PhanTramGiam { get; set; }

    public decimal? SoTienGiam { get; set; }

    public DateOnly NgayBatDau { get; set; }

    public DateOnly NgayKetThuc { get; set; }

    public bool DangSuDung { get; set; }

    public virtual ICollection<HopDongGoiTap> HopDongGoiTaps { get; set; } = new List<HopDongGoiTap>();
}
