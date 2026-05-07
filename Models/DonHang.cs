using System;
using System.Collections.Generic;

namespace themgiohang.Models;

public partial class DonHang
{
    public int MaDonHang { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public DateTime? NgayTao { get; set; }

    public decimal? TongTien { get; set; }

    public string? TrangThai { get; set; }

    public string? DiaChiGiao { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual TaiKhoan TenDangNhapNavigation { get; set; } = null!;
}
