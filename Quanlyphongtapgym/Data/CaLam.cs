using Quanlyphongtapgym.Data;

public partial class CaLam
{
    public int MaCa { get; set; }
    public string TenCa { get; set; } = null!;
    public TimeSpan GioBatDau { get; set; }
    public TimeSpan GioKetThuc { get; set; }

    public virtual ICollection<LichLamViecNhanVien> LichLamViecNhanViens { get; set; }
        = new List<LichLamViecNhanVien>();
}
