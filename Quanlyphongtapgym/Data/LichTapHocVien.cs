using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace Quanlyphongtapgym.Data   // PHẢI có .Data
{
    public partial class LichTapHocVien
    {
        public int MaLichTap { get; set; }
        public int MaHopDong { get; set; }
        public DateOnly NgayTap { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public string? GhiChu { get; set; }

        [ValidateNever]
        public virtual HopDongGoiTap MaHopDongNavigation { get; set; } = null!;
    }
}
