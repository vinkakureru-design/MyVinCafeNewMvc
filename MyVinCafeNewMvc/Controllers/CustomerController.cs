using Microsoft.AspNetCore.Mvc;
using MyVinCafeNewMvc.Data;
using System.Linq;

namespace MyVinCafeNewMvc.Controllers
{
    public class CustomerController : Controller
    {
        private readonly AppDbContext _context;

        public CustomerController(AppDbContext context)
        {
            _context = context;
        }

        // Halaman Beranda / Landing Page
        public IActionResult Index()
        {
            // Ambil 3 menu rekomendasi secara acak (atau menu terbaru)
            var rekomendasiMenu = _context.MenuCafe
                .Where(m => m.IsAvailable)
                .Take(3)
                .ToList();

            return View(rekomendasiMenu);
        }

        // Halaman Daftar Menu & Pemesanan
        public IActionResult Menu()
        {
            // Ambil semua menu yang tersedia, dikelompokkan berdasarkan kategori nanti di View
            var semuaMenu = _context.MenuCafe
                .Where(m => m.IsAvailable)
                .ToList();

            return View(semuaMenu);
        }
    }
}