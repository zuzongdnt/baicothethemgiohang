using System;
using System.Collections.Generic;

namespace themgiohang.Models;

public partial class ChiTietGioHang
{
    public int MaChiTiet { get; set; }

    public int MaGioHang { get; set; }

    public string MaSp { get; set; } = null!;

    public int SoLuong { get; set; }

    public virtual GioHang MaGioHangNavigation { get; set; } = null!;

    public virtual SanPham MaSpNavigation { get; set; } = null!;
}
