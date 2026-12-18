using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels
{
    /// <summary>
    /// Yeni randevu formundan alınacak alanları taşıyan ViewModel.
    /// Entity yerine ViewModel kullanmak over-posting saldırılarını önler.
    /// Kullanıcı ister kayıtlı hayvan seçer, ister aynı formdan yeni hayvan ekleyebilir.
    /// </summary>
    public class RandevuEkleVM
    {
        [Display(Name = "Kayıtlı Evcil Hayvan")]
        public int? PetId { get; set; }

        [StringLength(80, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Hayvan Adı")]
        public string? YeniPetAd { get; set; }

        [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Tür")]
        public string? YeniPetTur { get; set; }

        [StringLength(80, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Irk")]
        public string? YeniPetIrk { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime? YeniPetDogumTarihi { get; set; }

        [Range(0.1, 200, ErrorMessage = "{0} 0.1 ile 200 kg arasında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public double? YeniPetKilo { get; set; }

        [Required(ErrorMessage = "{0} seçilmelidir.")]
        [Display(Name = "Hizmet")]
        public int? HizmetId { get; set; }

        [Required(ErrorMessage = "{0} seçilmelidir.")]
        [Display(Name = "Veteriner Hekim")]
        public int? VeterinerId { get; set; }

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [Display(Name = "Randevu Tarih / Saat")]
        public DateTime? RandevuTarihi { get; set; }
    }
}