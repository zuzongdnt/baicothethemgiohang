using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using themgiohang.Models;

namespace themgiohang.Controllers
{
    // Yêu cầu phải đăng nhập mới được dùng giỏ hàng
    [Authorize]
    public class CartController : Controller
    {
        private readonly QuanLyThietBiContext _context;

        public CartController(QuanLyThietBiContext context)
        {
            _context = context;
        }

        // Lấy mã tài khoản (TenDangNhap) của người đang đăng nhập
        private string GetCurrentUser()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // GET: Cart
        public async Task<IActionResult> Index()
        {
            var username = GetCurrentUser();
            
            // Tìm giỏ hàng của user này
            var gioHang = await _context.GioHangs.FirstOrDefaultAsync(g => g.TenDangNhap == username);
            
            if (gioHang == null)
            {
                return View(new List<ChiTietGioHang>()); // Rỗng
            }

            // Lấy chi tiết giỏ hàng kèm theo thông tin Sản phẩm
            var chiTiet = await _context.ChiTietGioHangs
                .Include(c => c.MaSpNavigation)
                .Where(c => c.MaGioHang == gioHang.MaGioHang)
                .ToListAsync();

            return View(chiTiet);
        }

        // POST: Thêm vào giỏ
        public async Task<IActionResult> AddToCart(string id)
        {
            var username = GetCurrentUser();

            // 1. Kiểm tra user đã có Giỏ Hàng trong DB chưa
            var gioHang = await _context.GioHangs.FirstOrDefaultAsync(g => g.TenDangNhap == username);
            if (gioHang == null)
            {
                gioHang = new GioHang { TenDangNhap = username };
                _context.GioHangs.Add(gioHang);
                await _context.SaveChangesAsync(); // Lưu để lấy MaGioHang phát sinh
            }

            // 2. Kiểm tra sản phẩm đã có trong chi tiết giỏ chưa
            var chiTiet = await _context.ChiTietGioHangs
                .FirstOrDefaultAsync(c => c.MaGioHang == gioHang.MaGioHang && c.MaSp == id);

            if (chiTiet != null)
            {
                chiTiet.SoLuong += 1; // Đã có -> tăng số lượng
                _context.ChiTietGioHangs.Update(chiTiet);
            }
            else
            {
                // Chưa có -> thêm mới
                chiTiet = new ChiTietGioHang
                {
                    MaGioHang = gioHang.MaGioHang,
                    MaSp = id,
                    SoLuong = 1
                };
                _context.ChiTietGioHangs.Add(chiTiet);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // Xóa khỏi giỏ
        public async Task<IActionResult> RemoveFromCart(int idGioHang, string idSanPham)
        {
            var chiTiet = await _context.ChiTietGioHangs
                .FirstOrDefaultAsync(c => c.MaGioHang == idGioHang && c.MaSp == idSanPham);

            if (chiTiet != null)
            {
                _context.ChiTietGioHangs.Remove(chiTiet);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}