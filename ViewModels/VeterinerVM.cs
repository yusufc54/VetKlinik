using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace VetKlinik.ViewModels
{
    public class VeterinerVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Uzmanlık Alanı")]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [Display(Name = "Çalışma Başlangıç")]
        public TimeSpan BaslangicSaati { get; set; } = new TimeSpan(9, 0, 0);

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [Display(Name = "Çalışma Bitiş")]
        public TimeSpan BitisSaati { get; set; } = new TimeSpan(18, 0, 0);

        [Display(Name = "Verebildiği Hizmetler")]
        public List<int> SeciliHizmetIdleri { get; set; } = new();

        public string? MevcutHesapEmail { get; set; }

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "Giriş E-posta (Yeni hesap için)")]
        public string? Email { get; set; }

        [MinLength(3, ErrorMessage = "Şifre en az 3 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Giriş Şifresi (Yeni hesap için)")]
        public string? Sifre { get; set; }

        public List<SelectListItem> TumHizmetler { get; set; } = new();
    }
}