using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;
using System.Transactions;

namespace MyVinCafeNewMvc.Models
{
    public class MenuCafe
    {
        [Key]
        public int Id { get; set; }
        [Required] public string NamaMenu { get; set; } = string.Empty;
        [Required] public double Harga { get; set; }
        public string Deskripsi { get; set; } = string.Empty;
        public string Gambar { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;

    }
}
