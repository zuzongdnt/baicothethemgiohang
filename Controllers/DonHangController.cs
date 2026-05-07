using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using themgiohang.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace themgiohang.Controllers
{
    public class DonHangController : Controller
    {
        private readonly QuanLyThietBiContext _context;

        public DonHangController(QuanLyThietBiContext context)
        {
            _context = context;
        }

        // GET: DonHang
        public async Task<IActionResult> Index()
        {
            var quanLyThietBiContext = _context.DonHangs.Include(d => d.TenDangNhapNavigation);
            return View(await quanLyThietBiContext.ToListAsync());
        }

        // GET: DonHang/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donHang = await _context.DonHangs
                .Include(d => d.TenDangNhapNavigation)
                .FirstOrDefaultAsync(m => m.MaDonHang == id);
            if (donHang == null)
            {
                return NotFound();
            }

            return View(donHang);
        }

        // GET: DonHang/Create
        public IActionResult Create()
        {
            ViewData["TenDangNhap"] = new SelectList(_context.TaiKhoans, "TenDangNhap", "TenDangNhap");
            return View();
        }

        // POST: DonHang/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDonHang,TenDangNhap,NgayTao,TongTien,TrangThai,DiaChiGiao")] DonHang donHang)
        {
            if (ModelState.IsValid)
            {
                _context.Add(donHang);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TenDangNhap"] = new SelectList(_context.TaiKhoans, "TenDangNhap", "TenDangNhap", donHang.TenDangNhap);
            return View(donHang);
        }

        // GET: DonHang/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null)
            {
                return NotFound();
            }
            ViewData["TenDangNhap"] = new SelectList(_context.TaiKhoans, "TenDangNhap", "TenDangNhap", donHang.TenDangNhap);
            return View(donHang);
        }

        // POST: DonHang/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaDonHang,TenDangNhap,NgayTao,TongTien,TrangThai,DiaChiGiao")] DonHang donHang)
        {
            if (id != donHang.MaDonHang)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(donHang);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DonHangExists(donHang.MaDonHang))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["TenDangNhap"] = new SelectList(_context.TaiKhoans, "TenDangNhap", "TenDangNhap", donHang.TenDangNhap);
            return View(donHang);
        }

        // GET: DonHang/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donHang = await _context.DonHangs
                .Include(d => d.TenDangNhapNavigation)
                .FirstOrDefaultAsync(m => m.MaDonHang == id);
            if (donHang == null)
            {
                return NotFound();
            }

            return View(donHang);
        }

        // POST: DonHang/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang != null)
            {
                _context.DonHangs.Remove(donHang);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DonHangExists(int id)
        {
            return _context.DonHangs.Any(e => e.MaDonHang == id);
        }
        [Authorize]
[HttpGet]
public async Task<IActionResult> Checkout()
{
    var username = User.FindFirstValue(ClaimTypes.NameIdentifier);

    // Kiểm tra giỏ hàng
    var gioHang = await _context.GioHangs.FirstOrDefaultAsync(g => g.TenDangNhap == username);
    if (gioHang == null) return RedirectToAction("Index", "Cart");

    var chiTiet = await _context.ChiTietGioHangs
        .Include(c => c.MaSpNavigation)
        .Where(c => c.MaGioHang == gioHang.MaGioHang)
        .ToListAsync();

    if (!chiTiet.Any()) return RedirectToAction("Index", "Cart");

    // Tính tổng tiền gửi qua View
    ViewBag.TongTien = chiTiet.Sum(c => c.SoLuong * c.MaSpNavigation.GiaBan);
    
    return View();
}

[Authorize]
[HttpPost]
public async Task<IActionResult> Checkout(string DiaChiGiao)
{
    var username = User.FindFirstValue(ClaimTypes.NameIdentifier);
    var gioHang = await _context.GioHangs.FirstOrDefaultAsync(g => g.TenDangNhap == username);
    
    var chiTietGioHang = await _context.ChiTietGioHangs
        .Include(c => c.MaSpNavigation)
        .Where(c => c.MaGioHang == gioHang.MaGioHang)
        .ToListAsync();

    if (!chiTietGioHang.Any()) return RedirectToAction("Index", "Cart");

    // 1. Tạo Đơn hàng mới
    var donHang = new DonHang
    {
        TenDangNhap = username,
        NgayTao = DateTime.Now,
        TrangThai = "Chờ xử lý",
        DiaChiGiao = DiaChiGiao, // Lấy từ form do khách nhập
        TongTien = chiTietGioHang.Sum(c => c.SoLuong * c.MaSpNavigation.GiaBan)
    };
    _context.DonHangs.Add(donHang);
    await _context.SaveChangesAsync(); // Lưu để lấy MaDonHang

    // 2. Chuyển hàng từ Giỏ sang Chi tiết đơn hàng
    foreach (var item in chiTietGioHang)
    {
        var ctdh = new ChiTietDonHang
        {
            MaDonHang = donHang.MaDonHang,
            MaSp = item.MaSp,
            SoLuong = item.SoLuong,
            GiaMua = item.MaSpNavigation.GiaBan
        };
        _context.ChiTietDonHangs.Add(ctdh);
    }

    // 3. Xóa sạch giỏ hàng sau khi đặt thành công
    _context.ChiTietGioHangs.RemoveRange(chiTietGioHang);
    await _context.SaveChangesAsync();

    return RedirectToAction("Success");
}

public IActionResult Success()
{
    return View();
}
    }
}
