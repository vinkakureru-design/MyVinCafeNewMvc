using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyVinCafeNewMvc.Models
{
    public class OrderDetailCafe
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key ke tabel OrderCafe
        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public OrderCafe? Order { get; set; }

        // Menyimpan ID Menu yang dipesan
        public int MenuId { get; set; }

        // KITA SIMPAN NAMA & HARGA SAAT INI SEBAGAI SNAPSHOT
        // Kenapa? Supaya kalau besok harga kopi naik di database Menu, 
        // harga di riwayat pesanan (Order) yang lama tidak ikut berubah.
        public string NamaMenu { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal HargaSatuan { get; set; } = 0;

        public int Kuantitas { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; } = 0; // HargaSatuan * Kuantitas
    }
}