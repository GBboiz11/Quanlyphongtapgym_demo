using System;
using System.Collections.Generic;

namespace Quanlyphongtapgym.Data;

public partial class HopDongGoiTap
{
    public int MaHopDong { get; set; }

    public int MaHocVien { get; set; }

    public int MaGoiTap { get; set; }

    public int? MaKhuyenMai { get; set; }

    public DateOnly NgayBatDau { get; set; }

    public DateOnly NgayKetThuc { get; set; }

    public decimal TongTien { get; set; }

    public string TrangThai { get; set; } = null!;

    public int NguoiTao { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual GoiTap MaGoiTapNavigation { get; set; } = null!;

    public virtual HocVien MaHocVienNavigation { get; set; } = null!;

    public virtual KhuyenMai? MaKhuyenMaiNavigation { get; set; }

    public virtual NhanVien NguoiTaoNavigation { get; set; } = null!;
    public virtual ICollection<LichTapHocVien> LichTapHocViens { get; set; }
    = new List<LichTapHocVien>();
}
