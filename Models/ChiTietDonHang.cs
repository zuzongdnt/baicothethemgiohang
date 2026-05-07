using System;
using System.Collections.Generic;

namespace themgiohang.Models;

public partial class ChiTietDonHang
{
    public int MaDonHang { get; set; }

    public string MaSp { get; set; } = null!;

    public int SoLuong { get; set; }

    public decimal GiaMua { get; set; }

    public virtual DonHang MaDonHangNavigation { get; set; } = null!;

    public virtual SanPham MaSpNavigation { get; set; } = null!;
}
