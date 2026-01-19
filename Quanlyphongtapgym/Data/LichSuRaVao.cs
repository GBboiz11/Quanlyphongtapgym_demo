using System;
using System.Collections.Generic;

namespace Quanlyphongtapgym.Data;

public partial class LichSuRaVao
{
    public int MaRaVao { get; set; }

    public int MaHocVien { get; set; }

    public DateTime ThoiGianVao { get; set; }

    public DateTime? ThoiGianRa { get; set; }

    public string? GhiChu { get; set; }

    public virtual HocVien MaHocVienNavigation { get; set; } = null!;
}
