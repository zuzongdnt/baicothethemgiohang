using System;
using System.Collections.Generic;

namespace themgiohang.Models;

public partial class GioHang
{
    public int MaGioHang { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public DateTime? NgayTao { get; set; }

    public string? TrangThai { get; set; }

    public virtual ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();

    public virtual TaiKhoan TenDangNhapNavigation { get; set; } = null!;
}
