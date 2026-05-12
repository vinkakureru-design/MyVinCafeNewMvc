using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting; // Wajib untuk IWebHostEnvironment
using MyVinCafeNewMvc.Data;
using MyVinCafeNewMvc.Models;
using System.IO; // Wajib untuk Path dan FileStream
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization; // Untuk metode Async

namespace MyVinCafeNewMvc.Controllers
{
    [Authorize(Roles = "Admin, Owner")]
    public class BahanController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment; // Tambahkan ini

        // Inject AppDbContext dan IWebHostEnvironment di Constructor
        public BahanController(AppDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // GET: BahanController
        public ActionResult Index()
        {
            var bahan = _context.BahanCafe.ToList();
            return View(bahan);
        }

        // GET: BahanController/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var bahan = _context.BahanCafe.Find(id);
            if (bahan == null) return NotFound();
            return View(bahan);
        }

        // GET: BahanController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: BahanController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Tambahkan parameter IFormFile gambarFile
        public async Task<IActionResult> Create(BahanCafe bahan, IFormFile? gambarFile)
        {
            ModelState.Remove("Gambar");
            ModelState.Remove("gambarFile");

            if (ModelState.IsValid)
            {
                // Proses Simpan Gambar
                if (gambarFile != null && gambarFile.Length > 0)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    // Bikin nama file unik supaya tidak bentrok jika namanya sama
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(gambarFile.FileName);

                    // Lokasi simpan: wwwroot/img/bahan/
                    string uploadFolder = Path.Combine(wwwRootPath, "img", "bahan");
                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder); // Buat foldernya kalau belum ada
                    }

                    string path = Path.Combine(uploadFolder, fileName);
                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await gambarFile.CopyToAsync(fileStream); // Salin file ke folder
                    }

                    bahan.Gambar = fileName; // Simpan nama filenya ke Model untuk Database
                }

                _context.BahanCafe.Add(bahan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(bahan);
        }

        // GET: BahanController/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var bahan = _context.BahanCafe.Find(id);
            if (bahan == null) return NotFound();
            return View(bahan);
        }

        // POST: BahanController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BahanCafe bahan, IFormFile? gambarFile)
        {
            var existingBahan = _context.BahanCafe.Find(id);
            if (existingBahan == null) return NotFound();

            ModelState.Remove("Gambar");
            ModelState.Remove("gambarFile");

            if (ModelState.IsValid)
            {
                // Proses Edit Gambar
                if (gambarFile != null && gambarFile.Length > 0)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    string uploadFolder = Path.Combine(wwwRootPath, "img", "bahan");

                    // 1. Hapus gambar lama dari folder wwwroot jika ada
                    if (!string.IsNullOrEmpty(existingBahan.Gambar))
                    {
                        var oldImagePath = Path.Combine(uploadFolder, existingBahan.Gambar);
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    // 2. Simpan gambar baru
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(gambarFile.FileName);
                    string path = Path.Combine(uploadFolder, fileName);

                    if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);

                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await gambarFile.CopyToAsync(fileStream);
                    }

                    // 3. Update nama file di database
                    existingBahan.Gambar = fileName;
                }

                // Update data teks lainnya
                existingBahan.NamaBahan = bahan.NamaBahan;
                existingBahan.Stok = bahan.Stok;
                existingBahan.ButuhStok = bahan.ButuhStok;
                // existingBahan.Gambar tidak di-set di sini, karena kalau ga upload gambar baru, pakai gambar lama
                existingBahan.Kategori = bahan.Kategori;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(bahan);
        }

        // GET: BahanController/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var bahan = _context.BahanCafe.Find(id);
            if (bahan == null) return NotFound();
            return View(bahan);
        }

        // POST: BahanController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bahan = _context.BahanCafe.Find(id);
            if (bahan != null)
            {
                // Opsional tapi disarankan: Hapus juga gambarnya dari server saat bahan dihapus
                if (!string.IsNullOrEmpty(bahan.Gambar))
                {
                    var imagePath = Path.Combine(_hostEnvironment.WebRootPath, "img", "bahan", bahan.Gambar);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.BahanCafe.Remove(bahan);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}