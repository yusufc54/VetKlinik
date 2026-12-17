using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models
{
    /// <summary>
    /// Evcil hayvanların geçmiş ve yaklaşan aşı kayıtlarını tutan tablo.
    /// </summary>
    public class AsiKaydi
    {
        public int Id { get; set; }

        // Foreign Key (Yabancı Anahtar): Hangi evcil hayvana ait olduğunu tutar.
        // Zorunlu int olduğu için her aşı kaydının mutlaka bir evcil hayvanı olmalıdır.
        [Required]
        public int PetId { get; set; }

        // Navigation Property: Include(a => a.Pet) çağrıldığında EF Core tarafından doldurulur.
        // Tabloda sütun değildir. Include unutulursa null geleceği için nullable (?) tanımlanır.
        public Pet? Pet { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Aşı Adı")]
        public string AsiAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uygulama tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Uygulama Tarihi")]
        public DateTime UygulamaTarihi { get; set; }

        // Bir sonraki doz tarihi boş bırakılabilir (tek dozluk aşılar için nullable).
        [DataType(DataType.Date)]
        [Display(Name = "Sonraki Doz Tarihi")]
        public DateTime? SonrakiTarih { get; set; }
    }
}