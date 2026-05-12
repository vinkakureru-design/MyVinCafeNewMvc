using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting; 
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyVinCafeNewMvc.Data;
using MyVinCafeNewMvc.Models;
using System.IO; 
using System.Threading.Tasks; 

namespace MyVinCafeNewMvc.Controllers
{

    [Authorize(Roles = "Admin, Supervisor")]

    public class MenuController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment; 

        public MenuController(AppDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // GET: MenuController
        public ActionResult Index()
        {
            var menus = _context.MenuCafe.ToList();
            return View(menus);
        }

        // GET: MenuController/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var menu = _context.MenuCafe.Find(id);
            if (menu == null) return NotFound();
            return View(menu);
        }

        // GET: MenuController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MenuController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Tambahkan parameter IFormFile gambarFile
        public async Task<IActionResult> Create(MenuCafe cafe, IFormFile? gambarFile)
        {
            if (ModelState.IsValid)
            {
                // Proses Simpan Gambar
                if (gambarFile != null && gambarFile.Length > 0)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    // Bikin nama file unik supaya tidak bentrok jika namanya sama
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(gambarFile.FileName);

                    // Lokasi simpan: wwwroot/img/menu/
                    string uploadFolder = Path.Combine(wwwRootPath, "img", "menu");
                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder); // Buat foldernya kalau belum ada
                    }

                    string path = Path.Combine(uploadFolder, fileName);
                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await gambarFile.CopyToAsync(fileStream); // Salin file ke folder
                    }

                    cafe.Gambar = fileName; // Simpan nama filenya ke Model untuk Database
                }

                _context.MenuCafe.Add(cafe);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cafe);
        }

        // GET: MenuController/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var menu = _context.MenuCafe.Find(id);
            if (menu == null) return NotFound();
            return View(menu);
        }

        // POST: MenuController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MenuCafe cafe, IFormFile? gambarFile)
        {
            var existingMenu = _context.MenuCafe.Find(id);
            if (existingMenu == null) return NotFound();

            if (ModelState.IsValid)
            {
                // Proses Edit Gambar
                if (gambarFile != null && gambarFile.Length > 0)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    string uploadFolder = Path.Combine(wwwRootPath, "img", "menu");

                    // 1. Hapus gambar lama dari folder wwwroot jika ada
                    if (!string.IsNullOrEmpty(existingMenu.Gambar))
                    {
                        var oldImagePath = Path.Combine(uploadFolder, existingMenu.Gambar);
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
                    existingMenu.Gambar = fileName;
                }

                // Update data teks lainnya
                existingMenu.NamaMenu = cafe.NamaMenu;
                existingMenu.Deskripsi = cafe.Deskripsi;
                existingMenu.Harga = cafe.Harga;
                // existingMenu.Gambar tidak di-set di sini, karena kalau ga upload gambar baru, pakai gambar lama
                existingMenu.Kategori = cafe.Kategori;
                existingMenu.IsAvailable = cafe.IsAvailable;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cafe);
        }

        // GET: MenuController/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var menu = _context.MenuCafe.Find(id);
            if (menu == null) return NotFound();
            return View(menu);
        }

        // POST: MenuController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var menu = _context.MenuCafe.Find(id);
            if (menu != null)
            {
                // Opsional tapi disarankan: Hapus juga gambarnya dari server saat menu dihapus
                if (!string.IsNullOrEmpty(menu.Gambar))
                {
                    var imagePath = Path.Combine(_hostEnvironment.WebRootPath, "img", "menu", menu.Gambar);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.MenuCafe.Remove(menu);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}