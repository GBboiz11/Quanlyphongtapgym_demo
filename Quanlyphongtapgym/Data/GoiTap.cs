using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Quanlyphongtapgym.Data;

public partial class GoiTap
{
    public int MaGoiTap { get; set; }

    [Required]
    public string TenGoiTap { get; set; } = null!;

    [Range(1, 365)]
    public int SoNgay { get; set; }

    [Range(0, double.MaxValue)]
    public decimal DonGia { get; set; }

    public string? MoTa { get; set; }

    public bool DangSuDung { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual ICollection<HopDongGoiTap> HopDongGoiTaps { get; set; } = new List<HopDongGoiTap>();
}
