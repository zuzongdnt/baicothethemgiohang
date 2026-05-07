using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using themgiohang.Models;

namespace quanlisanpham.ViewComponents
{
    public class LoaiLaptopMenuViewComponent : ViewComponent
    {
        private readonly QuanLyThietBiContext _context;

        public LoaiLaptopMenuViewComponent(QuanLyThietBiContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var loaiList = await _context.LoaiLaptops.ToListAsync();
            return View(loaiList);
        }
    }
}
