using System;
using System.Collections.Generic;

namespace Quanlyphongtapgym.Data;

public partial class HoaDon
{
    public int MaHoaDon { get; set; }

    public DateTime NgayLap { get; set; }

    public int? MaHocVien { get; set; }

    public decimal TongTien { get; set; }

    public int NguoiLap { get; set; }

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

    public virtual HocVien? MaHocVienNavigation { get; set; }

    public virtual NhanVien NguoiLapNavigation { get; set; } = null!;
}
