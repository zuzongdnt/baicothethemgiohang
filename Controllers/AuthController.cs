using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using themgiohang.Models;

namespace themgiohang.Controllers
{
    public class AuthController : Controller
    {
        private readonly QuanLyThietBiContext _context;

        public AuthController(QuanLyThietBiContext context)
        {
            _context = context;
        }

        // GET: Đăng nhập
        public IActionResult Login()
        {
            return View();
        }

        // POST: Đăng nhập
        [HttpPost]
        public async Task<IActionResult> Login(string TenDangNhap, string MatKhau)
        {
            var user = await _context.TaiKhoans
                .FirstOrDefaultAsync(u => u.TenDangNhap == TenDangNhap && u.MatKhau == MatKhau);

            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.HoTen),
                    new Claim(ClaimTypes.NameIdentifier, user.TenDangNhap),
                    new Claim(ClaimTypes.Role, user.VaiTro) // "Admin" hoặc "KhachHang"
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }

        // GET: Đăng xuất
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // GET: Đăng ký
        public IActionResult Register()
        {
            return View();
        }

        // POST: Đăng ký
        [HttpPost]
        public async Task<IActionResult> Register(TaiKhoan tk)
        {
            // 1. Kiểm tra xem Tên đăng nhập này đã có ai xài chưa
            var checkUser = await _context.TaiKhoans
                .FirstOrDefaultAsync(u => u.TenDangNhap == tk.TenDangNhap);
                
            if (checkUser != null)
            {
                // Báo lỗi đỏ lên màn hình dưới cái ô Tên Đăng Nhập
                ModelState.AddModelError("TenDangNhap", "Tên gọi này đã có người xài rồi, chọn tên khác cho ngầu hơn đi!");
                return View(tk);
            }

            // 2. Tắt kiểm tra (Bỏ qua validation) cho những cột mình sẽ tự gán ngầm
            ModelState.Remove("VaiTro");
            ModelState.Remove("TrangThai");
            
            // Gỡ luôn validation của các List khóa ngoại do Entity Framework tự sinh ra (nếu có)
            ModelState.Remove("GioHangs"); 
            ModelState.Remove("HoaDons");

            if (ModelState.IsValid)
            {
                // 3. Gán giá trị mặc định cho thành viên mới
                tk.VaiTro = "KhachHang";
                tk.TrangThai = true;

                // 4. Lưu vào cơ sở dữ liệu
                _context.TaiKhoans.Add(tk);
                await _context.SaveChangesAsync();

                // 5. Tạo sẵn 1 giỏ hàng rỗng cho user này để lúc Login layout không bị lỗi Null
                try 
                {
                    var newCart = new GioHang {
                        TenDangNhap = tk.TenDangNhap
                    };
                    _context.GioHangs.Add(newCart);
                    await _context.SaveChangesAsync();
                } 
                catch 
                { 
                    // Bỏ qua an toàn nếu bảng GioHang của bạn yêu cầu thêm dữ liệu khác lúc tạo mới
                }

                // Chuyển hướng về trang Đăng nhập
                return RedirectToAction("Login");
            }
            
            // Nhả lại form kèm lỗi nếu có
            return View(tk);
        }
    }
}