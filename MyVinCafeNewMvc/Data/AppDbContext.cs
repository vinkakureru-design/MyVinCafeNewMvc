using Microsoft.EntityFrameworkCore;
using MyVinCafeNewMvc.Models;

namespace MyVinCafeNewMvc.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Models.BahanCafe> BahanCafe { get; set; }
        public DbSet<Models.AlatCafe> AlatCafe { get; set; }
        public DbSet<Models.MenuCafe> MenuCafe { get; set; }
        public DbSet<Models.Users> Users { get; set; }
        public DbSet<OrderCafe> OrderCafe { get; set; }
        public DbSet<OrderDetailCafe> OrderDetailCafe { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Data Seeding untuk tabel Users
            modelBuilder.Entity<Users>().HasData(
                new Users
                {
                    Id = 1, // Id wajib diisi manual saat seeding
                    Username = "admin-vindi",
                    Password = "admin123", // Ingat untuk mengganti password yang lebih aman nanti
                    NamaLengkap = "Administrator MyVinCafe",
                    Email = "admin@myvincafe.com",
                    Role = "Admin",
                    UserIsEmployee = true
                }
            );
        }
    }
}
