using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels
{
    /// <summary>
    /// Giriş formundan e-posta, şifre ve "Beni Hatırla" bilgisini taşır.
    /// </summary>
    public class GirisVM
    {
        [Required(ErrorMessage = "E-posta adresi boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre boş bırakılamaz.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = string.Empty;

        [Display(Name = "Beni Hatırla")]
        public bool BeniHatirla { get; set; }
    }
}