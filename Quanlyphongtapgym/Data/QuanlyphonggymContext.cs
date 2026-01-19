using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Quanlyphongtapgym.Data;

public partial class QuanlyphonggymContext : DbContext
{
    public QuanlyphonggymContext()
    {
    }

    public QuanlyphonggymContext(DbContextOptions<QuanlyphonggymContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }

    public virtual DbSet<GoiTap> GoiTaps { get; set; }

    public virtual DbSet<HoaDon> HoaDons { get; set; }

    public virtual DbSet<HocVien> HocViens { get; set; }

    public virtual DbSet<HopDongGoiTap> HopDongGoiTaps { get; set; }

    public virtual DbSet<KhuyenMai> KhuyenMais { get; set; }

    public virtual DbSet<LichSuRaVao> LichSuRaVaos { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }
    public virtual DbSet<CaLam> CaLams { get; set; }
    public virtual DbSet<LichLamViecNhanVien> LichLamViecNhanViens { get; set; }

    public virtual DbSet<LichTapHocVien> LichTapHocViens { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-NC737UO\\SQLEXPRESS;Initial Catalog=Quanlyphonggym;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietHoaDon>(entity =>
        {
            entity.HasKey(e => e.MaChiTiet).HasName("PK__ChiTietH__CDF0A114C8BD3AED");

            entity.ToTable("ChiTietHoaDon");

            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ThanhTien)
                .HasComputedColumnSql("([SoLuong]*[DonGia])", true)
                .HasColumnType("decimal(29, 2)");

            entity.HasOne(d => d.MaHoaDonNavigation).WithMany(p => p.ChiTietHoaDons)
                .HasForeignKey(d => d.MaHoaDon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHD_HoaDon");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.ChiTietHoaDons)
                .HasForeignKey(d => d.MaSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHD_SanPham");
        });

        modelBuilder.Entity<GoiTap>(entity =>
        {
            entity.HasKey(e => e.MaGoiTap).HasName("PK__GoiTap__9B30D65869E1BAA5");

            entity.ToTable("GoiTap");

            entity.Property(e => e.DangSuDung).HasDefaultValue(true);
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TenGoiTap).HasMaxLength(100);
        });

        modelBuilder.Entity<HoaDon>(entity =>
        {
            entity.HasKey(e => e.MaHoaDon).HasName("PK__HoaDon__835ED13B6B6C1394");

            entity.ToTable("HoaDon");

            entity.Property(e => e.NgayLap).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MaHocVienNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.MaHocVien)
                .HasConstraintName("FK_HoaDon_HocVien");

            entity.HasOne(d => d.NguoiLapNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.NguoiLap)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HoaDon_NhanVien");
        });

        modelBuilder.Entity<HocVien>(entity =>
        {
            entity.HasKey(e => e.MaHocVien).HasName("PK__HocVien__685B0E6AB47C0E7E");

            entity.ToTable("HocVien");

            entity.HasIndex(e => e.MaThe, "UQ__HocVien__314EEAAE362F7984").IsUnique();

            entity.Property(e => e.DiaChi).HasMaxLength(200);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MaThe)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("Dang hoat dong");
        });

        modelBuilder.Entity<HopDongGoiTap>(entity =>
        {
            entity.HasKey(e => e.MaHopDong).HasName("PK__HopDongG__36DD434258C29ABA");

            entity.ToTable("HopDongGoiTap");

            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("Dang hoat dong");

            entity.HasOne(d => d.MaGoiTapNavigation).WithMany(p => p.HopDongGoiTaps)
                .HasForeignKey(d => d.MaGoiTap)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HDGoiTap_GoiTap");

            entity.HasOne(d => d.MaHocVienNavigation).WithMany(p => p.HopDongGoiTaps)
                .HasForeignKey(d => d.MaHocVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HDGoiTap_HocVien");

            entity.HasOne(d => d.MaKhuyenMaiNavigation).WithMany(p => p.HopDongGoiTaps)
                .HasForeignKey(d => d.MaKhuyenMai)
                .HasConstraintName("FK_HDGoiTap_KhuyenMai");

            entity.HasOne(d => d.NguoiTaoNavigation).WithMany(p => p.HopDongGoiTaps)
                .HasForeignKey(d => d.NguoiTao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HDGoiTap_NhanVien");
        });

        modelBuilder.Entity<KhuyenMai>(entity =>
        {
            entity.HasKey(e => e.MaKhuyenMai).HasName("PK__KhuyenMa__6F56B3BD31E333CB");

            entity.ToTable("KhuyenMai");

            entity.Property(e => e.DangSuDung).HasDefaultValue(true);
            entity.Property(e => e.PhanTramGiam).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.SoTienGiam).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TenKhuyenMai).HasMaxLength(100);
        });

        modelBuilder.Entity<LichSuRaVao>(entity =>
        {
            entity.HasKey(e => e.MaRaVao).HasName("PK__LichSuRa__1B088BF4FDCD6CAC");

            entity.ToTable("LichSuRaVao");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.ThoiGianVao).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.MaHocVienNavigation).WithMany(p => p.LichSuRaVaos)
                .HasForeignKey(d => d.MaHocVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LSRaVao_HocVien");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNhanVien).HasName("PK__NhanVien__77B2CA47AF75A405");

            entity.ToTable("NhanVien");

            entity.Property(e => e.ChucVu).HasMaxLength(50);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("Dang lam");
        });
        modelBuilder.Entity<CaLam>(entity =>
        {
            entity.ToTable("CaLam");
            entity.HasKey(e => e.MaCa);
            entity.Property(e => e.MaCa).ValueGeneratedOnAdd();
            entity.Property(e => e.GioBatDau).HasColumnType("time(7)");
            entity.Property(e => e.GioKetThuc).HasColumnType("time(7)");
        });

        modelBuilder.Entity<LichLamViecNhanVien>(entity =>
        {
            entity.ToTable("LichLamViecNhanVien");
            entity.HasKey(e => e.MaLich);
            entity.Property(e => e.MaLich).ValueGeneratedOnAdd();
            entity.Property(e => e.NgayLam).HasColumnType("date");

            entity.HasOne(d => d.MaNhanVienNavigation)
                  .WithMany(p => p.LichLamViecNhanViens)
                  .HasForeignKey(d => d.MaNhanVien)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK_LichLamViecNhanVien_NhanVien");

            entity.HasOne(d => d.MaCaNavigation)
                  .WithMany(p => p.LichLamViecNhanViens)
                  .HasForeignKey(d => d.MaCa)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK_LichLamViecNhanVien_CaLam");
        });

        modelBuilder.Entity<LichTapHocVien>(entity =>
        {
            entity.HasKey(e => e.MaLichTap);
            entity.ToTable("LichTapHocVien");

            entity.Property(e => e.NgayTap);
            entity.Property(e => e.GioBatDau).HasColumnType("time");
            entity.Property(e => e.GioKetThuc).HasColumnType("time");

            entity.HasOne(d => d.MaHopDongNavigation)
                .WithMany(p => p.LichTapHocViens)
                .HasForeignKey(d => d.MaHopDong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LichTapHocVien_HopDongGoiTap");
        });


        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSanPham).HasName("PK__SanPham__FAC7442D3C57E00B");

            entity.ToTable("SanPham");

            entity.Property(e => e.DangKinhDoanh).HasDefaultValue(true);
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TenSanPham).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
