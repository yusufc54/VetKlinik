using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels
{
    public class HizmetVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Hizmet Adı")]
        public string Ad { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [Range(5, 480, ErrorMessage = "{0} 5 ile 480 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (Dakika)")]
        public int? SureDakika { get; set; }

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [Range(1, 100000, ErrorMessage = "{0} 1 ile 100.000 ₺ arasında olmalıdır.")]
        [Display(Name = "Ücret (₺)")]
        public decimal? Ucret { get; set; }
    }
}