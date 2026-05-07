using System;
using System.Collections.Generic;

namespace themgiohang.Models;

public partial class ThietBi
{
    public string MaThietBi { get; set; } = null!;

    public string TenThietBi { get; set; } = null!;

    public int SoLuongTon { get; set; }

    public decimal GiaBan { get; set; }

    public string? HinhAnh { get; set; }
}
