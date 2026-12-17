using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace VetKlinik.ViewModels
{
    public class AsiVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
        [Display(Name = "Evcil Hayvan")]
        public int PetId { get; set; }

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Aşı Adı")]
        public string AsiAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} boş bırakılamaz.")]
        [DataType(DataType.Date)]
        [Display(Name = "Uygulama Tarihi")]
        public DateTime UygulamaTarihi { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Bir Sonraki Doz Tarihi")]
        public DateTime? SonrakiTarih { get; set; }

        // Açılır liste (dropdown) için evcil hayvanlar
        public List<SelectListItem> PetListesi { get; set; } = new();
    }
}