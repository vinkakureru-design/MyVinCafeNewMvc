using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyVinCafeNewMvc.Data;
using MyVinCafeNewMvc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MyVinCafeNewMvc.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpPost]
        public async Task<IActionResult> Checkout([FromBody] List<CartItemDto> cartItems)
        {
            if (cartItems == null || !cartItems.Any())
            {
                return BadRequest(new { success = false, message = "Keranjang Anda masih kosong!" });
            }

            bool isMember = User.Identity != null && User.Identity.IsAuthenticated;

            string namaPemesan = isMember ? (User.FindFirst("NamaLengkap")?.Value ?? User.Identity!.Name!) : "Tamu (Guest)";

            int? userId = null;
            if (isMember)
            {
                var username = User.FindFirst(ClaimTypes.Name)?.Value;
                var userDb = _context.Users.FirstOrDefault(u => u.Username == username);
                if (userDb != null) userId = userDb.Id;
            }

            decimal totalHargaAsli = 0;
            foreach (var item in cartItems)
            {
                totalHargaAsli += (item.Harga * item.Qty);
            }

            decimal diskon = 0;
            if (isMember)
            {
                diskon = totalHargaAsli * 0.05m; 
            }

            decimal totalBayar = totalHargaAsli - diskon;

            // 4. Buat Record Order Utama
            var orderBaru = new OrderCafe
            {
                NamaPemesan = namaPemesan,
                IsMember = isMember,
                UserId = userId,
                TotalHargaAsli = totalHargaAsli,
                Diskon = diskon,
                TotalBayar = totalBayar,
                TanggalOrder = DateTime.Now,
                StatusPesanan = "Menunggu Pembayaran"
            };

            foreach (var item in cartItems)
            {
                orderBaru.OrderDetails.Add(new OrderDetailCafe
                {
                    MenuId = item.Id,
                    NamaMenu = item.Nama,
                    HargaSatuan = item.Harga,
                    Kuantitas = item.Qty,
                    SubTotal = item.Harga * item.Qty
                });
            }

            _context.OrderCafe.Add(orderBaru);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Pesanan berhasil dibuat!",
                redirectUrl = Url.Action("Success", "Order", new { id = orderBaru.Id })
            });
        }

        public async Task<IActionResult> Success(int id)
        {
            var order = await _context.OrderCafe
                                      .Include(o => o.OrderDetails) 
                                      .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) return NotFound();

            return View(order);
        }
    }

    public class CartItemDto
    {
        public int Id { get; set; }
        public string Nama { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int Qty { get; set; }
    }
}