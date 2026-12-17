using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels
{
    public class PetVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Hayvan Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Tür")]
        public string Tur { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Irk")]
        public string? Irk { get; set; }

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime DogumTarihi { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [Range(0.1, 200, ErrorMessage = "{0} 0.1 ile 200 kg arasında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public double? Kilo { get; set; }
    }
}