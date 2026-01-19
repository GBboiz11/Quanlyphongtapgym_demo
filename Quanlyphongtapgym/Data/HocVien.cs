using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Quanlyphongtapgym.Data;

public partial class HocVien
{
    public int MaHocVien { get; set; }

    [Required]
    public string HoTen { get; set; } = null!;

    public string GioiTinh { get; set; } = null!;

    public DateOnly NgaySinh { get; set; }

    public string? DiaChi { get; set; }

    [Required]
    public string SoDienThoai { get; set; } = null!;

    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    public string MaThe { get; set; } = null!;

    public string TrangThai { get; set; } = null!;

    public DateTime NgayTao { get; set; }

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual ICollection<HopDongGoiTap> HopDongGoiTaps { get; set; } = new List<HopDongGoiTap>();

    public virtual ICollection<LichSuRaVao> LichSuRaVaos { get; set; } = new List<LichSuRaVao>();
}
