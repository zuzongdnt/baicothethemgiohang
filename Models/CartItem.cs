namespace themgiohang.Models
{
    public class CartItem
    {
        public string MaSp { get; set; } = null!;
        public string TenSp { get; set; } = null!;
        public decimal GiaBan { get; set; }
        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }
        public decimal ThanhTien => GiaBan * SoLuong;
    }
}