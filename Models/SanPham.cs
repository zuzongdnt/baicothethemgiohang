using System;
using System.Collections.Generic;

namespace themgiohang.Models;

public partial class SanPham
{
    public string MaSp { get; set; } = null!;

    public string MaLoai { get; set; } = null!;

    public string TenSp { get; set; } = null!;

    public decimal GiaBan { get; set; }

    public int SoLuongTon { get; set; }

    public string Cpu { get; set; } = null!;

    public string Ram { get; set; } = null!;

    public string OCung { get; set; } = null!;

    public string Vga { get; set; } = null!;

    public string ManHinh { get; set; } = null!;

    public string HeDieuHanh { get; set; } = null!;

    public string? Pin { get; set; }

    public double? TrongLuong { get; set; }

    public string? ChatLieu { get; set; }

    public int? NamRaMat { get; set; }

    public string? HinhAnh { get; set; }

    public bool? TrangThai { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();

    public virtual LoaiLaptop MaLoaiNavigation { get; set; } = null!;
}
