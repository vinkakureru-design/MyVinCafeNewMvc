using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyVinCafeNewMvc.Data;
using MyVinCafeNewMvc.Models;

namespace MyVinCafeNewMvc.Controllers
{
    // Batasi hanya untuk role Admin atau Kasir
    [Authorize(Roles = "Admin,Kasir")]
    public class KasirController : Controller
    {
        private readonly AppDbContext _context;

        public KasirController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Halaman Utama Kasir (Daftar Pesanan)
        public async Task<IActionResult> Index()
        {
            // Ambil semua pesanan, urutkan dari yang paling baru
            // Include OrderDetails agar kita bisa lihat itemnya
            var orders = await _context.OrderCafe
                                 .Include(o => o.OrderDetails)
                                 .OrderByDescending(o => o.TanggalOrder)
                                 .ToListAsync();
            return View(orders);
        }

        // 2. Fungsi untuk Mengubah Status Pesanan (AJAX / Form Post)
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string statusBaru)
        {
            var order = await _context.OrderCafe.FindAsync(id);
            if (order != null)
            {
                order.StatusPesanan = statusBaru;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // 3. Halaman Menu Pembayaran
        public async Task<IActionResult> Bayar(int id)
        {
            var order = await _context.OrderCafe
                                 .Include(o => o.OrderDetails)
                                 .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            // Jika sudah selesai/dibayar, arahkan langsung ke cetak struk
            if (order.StatusPesanan == "Selesai") return RedirectToAction("Struk", new { id = order.Id });

            return View(order);
        }

        // 4. Proses Logika Pembayaran
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProsesBayar(int id, decimal uangDiterima)
        {
            var order = await _context.OrderCafe.FindAsync(id);
            if (order == null) return NotFound();

            if (uangDiterima >= order.TotalBayar)
            {
                order.UangDiterima = uangDiterima;
                order.Kembalian = uangDiterima - order.TotalBayar;
                order.StatusPesanan = "Selesai"; // Otomatis ubah status jadi Selesai

                await _context.SaveChangesAsync();

                // Bawa ke halaman cetak struk
                return RedirectToAction("Struk", new { id = order.Id });
            }

            // Jika uang kurang
            TempData["Error"] = "Uang yang diterima kurang dari total tagihan!";
            return RedirectToAction("Bayar", new { id = order.Id });
        }

        // 5. Halaman Cetak Struk
        public async Task<IActionResult> Struk(int id)
        {
            var order = await _context.OrderCafe
                                 .Include(o => o.OrderDetails)
                                 .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }
    }
}