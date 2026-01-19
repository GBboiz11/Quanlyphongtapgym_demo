using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Quanlyphongtapgym.Data;

public partial class NhanVien
{
    public int MaNhanVien { get; set; }

    public string HoTen { get; set; } = null!;

    public string? SoDienThoai { get; set; }

    public string? Email { get; set; }

    public string ChucVu { get; set; } = null!;

    public string TrangThai { get; set; } = null!;

    public DateTime NgayTao { get; set; }

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual ICollection<HopDongGoiTap> HopDongGoiTaps { get; set; } = new List<HopDongGoiTap>();
    public virtual ICollection<LichLamViecNhanVien> LichLamViecNhanViens { get; set; }
    = new List<LichLamViecNhanVien>();

    [NotMapped]                       // KHÔNG tạo cột trong DB
    public string? TrangThaiHienTai { get; set; }
}
