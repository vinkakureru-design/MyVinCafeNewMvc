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
    [Authorize(Roles = "Admin, Supervisor")] 
    public class AlatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment; // Tambahkan ini

        // Inject AppDbContext dan IWebHostEnvironment di Constructor
        public AlatController(AppDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // GET: AlatController
        public ActionResult Index()
        {
            var bahan = _context.AlatCafe.ToList();
            return View(bahan);
        }

        // GET: AlatController/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var alat = _context.AlatCafe.Find(id);
            if (alat == null) return NotFound();
            return View(alat);
        }

        // GET: AlatController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: BahanController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Tambahkan parameter IFormFile gambarFile
        public async Task<IActionResult> Create(AlatCafe alat, IFormFile? gambarFile)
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

                    // Lokasi simpan: wwwroot/img/alat/
                    string uploadFolder = Path.Combine(wwwRootPath, "img", "alat");
                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder); // Buat foldernya kalau belum ada
                    }

                    string path = Path.Combine(uploadFolder, fileName);
                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await gambarFile.CopyToAsync(fileStream); // Salin file ke folder
                    }

                    alat.Gambar = fileName; // Simpan nama filenya ke Model untuk Database
                }

                _context.AlatCafe.Add(alat);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(alat);
        }

        // GET: AlatController/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var alat = _context.AlatCafe.Find(id);
            if (alat == null) return NotFound();
            return View(alat);
        }

        // POST: AlatController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AlatCafe alat, IFormFile? gambarFile)
        {
            var existingAlat = _context.AlatCafe.Find(id);
            if (existingAlat == null) return NotFound();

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
                    if (!string.IsNullOrEmpty(existingAlat.Gambar))
                    {
                        var oldImagePath = Path.Combine(uploadFolder, existingAlat.Gambar);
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
                    existingAlat.Gambar = fileName;
                }

                // Update data teks lainnya
                existingAlat.NamaAlat = alat.NamaAlat;
                existingAlat.Deskripsi = alat.Deskripsi;
                existingAlat.Tersedia = alat.Tersedia;

                _context.AlatCafe.Update(existingAlat);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(alat);
        }

        // GET: AlatController/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var alat = _context.AlatCafe.Find(id);
            if (alat == null) return NotFound();
            return View(alat);
        }

        // POST: AlatController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var alat = _context.AlatCafe.Find(id);
            if (alat != null)
            {
                // Opsional tapi disarankan: Hapus juga gambarnya dari server saat alat dihapus
                if (!string.IsNullOrEmpty(alat.Gambar))
                {
                    var imagePath = Path.Combine(_hostEnvironment.WebRootPath, "img", "bahan", alat.Gambar);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.AlatCafe.Remove(alat);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}