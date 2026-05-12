using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyVinCafeNewMvc.Models
{
    public class OrderCafe
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama pemesan wajib diisi!")]
        [Display(Name = "Nama Pemesan")]
        public string NamaPemesan { get; set; } = string.Empty;

        [Display(Name = "Apakah Pelanggan Member?")]
        public bool IsMember { get; set; } = false;

        // Jika dia member, kita simpan User ID-nya. 
        // Tanda tanya (?) artinya boleh kosong (null) jika dia hanya tamu.
        public int? UserId { get; set; }

        // Menggunakan tipe 'decimal' sangat disarankan untuk uang/harga
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total Harga Asli")]
        public decimal TotalHargaAsli { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Diskon (5% untuk Member)")]
        public decimal Diskon { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total yang Harus Dibayar")]
        public decimal TotalBayar { get; set; } = 0;

        [Display(Name = "Waktu Pemesanan")]
        public DateTime TanggalOrder { get; set; } = DateTime.Now;

        // Status pesanan: "Menunggu Pembayaran", "Diproses Dapur", "Selesai", "Dibatalkan"
        [Display(Name = "Status Pesanan")]
        public string StatusPesanan { get; set; } = "Menunggu Pembayaran";
        [Column(TypeName = "decimal(18,2)")]
        public decimal UangDiterima { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Kembalian { get; set; } = 0;

        // Relasi One-to-Many: 1 Order bisa punya banyak Menu (OrderDetails)
        public List<OrderDetailCafe> OrderDetails { get; set; } = new List<OrderDetailCafe>();
    }
}