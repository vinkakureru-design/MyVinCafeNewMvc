using System.ComponentModel.DataAnnotations;

namespace MyVinCafeNewMvc.Models
{
    public class BahanCafe
    {
        [Key] public int Id { get; set; }
        [Required] public string NamaBahan { get; set; } = string.Empty;
        public int ButuhStok { get; set; } = 0;
        public int Stok { get; set; } = 0;
        public string Kategori { get; set; } = string.Empty;
        public string Gambar { get; set; } = string.Empty;
    }
}
