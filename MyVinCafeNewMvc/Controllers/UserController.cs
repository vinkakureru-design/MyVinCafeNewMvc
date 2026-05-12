using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyVinCafeNewMvc.Data;
using MyVinCafeNewMvc.Models;

namespace MyVinCafeNewMvc.Controllers
{
    
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // GET: UserController
        public ActionResult Index()
        {
            var users = _context.Users.Where(k => k.UserIsEmployee == true).ToList();
            return View(users);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int? id)
        { 
            if (id == null)
            {
                return NotFound();
            }

            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Users user)
        {
            if (ModelState.IsValid)
            {
                bool usernameExists = _context.Users.Any(u => u.Username == user.Username);
                if (usernameExists)
                {
                    ModelState.AddModelError("Username", "Username sudah digunakan. Silakan pilih username lain.");
                    return View();
                }
                
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Users UpdateUser)
        {
            if (ModelState.IsValid)
            {
                var userDb = _context.Users.Find(id);
                if (userDb == null)
                {
                    return NotFound();
                }

                userDb.Username = UpdateUser.Username;
                userDb.Password = UpdateUser.Password;
                userDb.NamaLengkap = UpdateUser.NamaLengkap;
                userDb.Email = UpdateUser.Email;
                userDb.Role = UpdateUser.Role;
                userDb.UserIsEmployee = UpdateUser.UserIsEmployee;

                _context.Users.Update(userDb);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(UpdateUser);
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: UserController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
