using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace MyVinCafeNewMvc.Models
{
    public class Users
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [Display(Name = "Username wajib diisi!")]
        public string Username { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Password wajib diisi!")]
        public string Password { get; set; } = string.Empty;
        [Display(Name = "Nama Lengkap")]
        public string NamaLengkap { get; set; } = string.Empty;
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;
        [Display(Name = "Role")]
        public string Role { get; set; } = string.Empty;
        public bool UserIsEmployee { get; set; } = false;

    }
}
