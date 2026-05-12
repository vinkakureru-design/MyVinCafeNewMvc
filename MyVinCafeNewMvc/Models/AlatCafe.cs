using System.ComponentModel.DataAnnotations;

namespace MyVinCafeNewMvc.Models
{
    public class AlatCafe
    {
        [Key] public int Id { get; set; }
        [Required] public string NamaAlat { get; set; } = string.Empty;
        public string Deskripsi { get; set; } = string.Empty;
        public int Tersedia { get; set; } = 0;
        public string Gambar { get; set; } = string.Empty;
    }
}
