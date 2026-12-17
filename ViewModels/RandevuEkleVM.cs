using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels
{
    /// <summary>
    /// Yeni randevu formundan alınacak alanları taşıyan ViewModel.
    /// Entity yerine ViewModel kullanmak over-posting saldırılarını önler (H04).
    /// Durum ve Ucret alanları burada bilerek yoktur; bunları sunucu belirler.
    /// </summary>
    public class RandevuEkleVM
    {
        // Değer tiplerinde (int, DateTime) [Required]'ın çalışması için nullable (?) olmalıdır.
        // Yoksa boş gönderimde Model Binding İngilizce hata üretir (H06).
        [Required(ErrorMessage = "{0} seçilmelidir.")]
        [Display(Name = "Evcil Hayvan")]
        public int? PetId { get; set; }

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