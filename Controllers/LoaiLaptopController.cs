using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using themgiohang.Models;

namespace themgiohang.Controllers
{
    public class LoaiLaptopController : Controller
    {
        private readonly QuanLyThietBiContext _context;

        public LoaiLaptopController(QuanLyThietBiContext context)
        {
            _context = context;
        }

        // GET: LoaiLaptop
        public async Task<IActionResult> Index()
        {
            return View(await _context.LoaiLaptops.ToListAsync());
        }

        // GET: LoaiLaptop/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiLaptop = await _context.LoaiLaptops
                .FirstOrDefaultAsync(m => m.MaLoai == id);
            if (loaiLaptop == null)
            {
                return NotFound();
            }

            return View(loaiLaptop);
        }

        // GET: LoaiLaptop/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: LoaiLaptop/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaLoai,TenLoai,MoTa")] LoaiLaptop loaiLaptop)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loaiLaptop);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(loaiLaptop);
        }

        // GET: LoaiLaptop/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiLaptop = await _context.LoaiLaptops.FindAsync(id);
            if (loaiLaptop == null)
            {
                return NotFound();
            }
            return View(loaiLaptop);
        }

        // POST: LoaiLaptop/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("MaLoai,TenLoai,MoTa")] LoaiLaptop loaiLaptop)
        {
            if (id != loaiLaptop.MaLoai)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loaiLaptop);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoaiLaptopExists(loaiLaptop.MaLoai))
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
            return View(loaiLaptop);
        }

        // GET: LoaiLaptop/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiLaptop = await _context.LoaiLaptops
                .FirstOrDefaultAsync(m => m.MaLoai == id);
            if (loaiLaptop == null)
            {
                return NotFound();
            }

            return View(loaiLaptop);
        }

        // POST: LoaiLaptop/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var loaiLaptop = await _context.LoaiLaptops.FindAsync(id);
            if (loaiLaptop != null)
            {
                _context.LoaiLaptops.Remove(loaiLaptop);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LoaiLaptopExists(string id)
        {
            return _context.LoaiLaptops.Any(e => e.MaLoai == id);
        }
    }
}
