namespace VetKlinik.DTOs
{
    public class VeterinerDto
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string UzmanlikAlani { get; set; } = string.Empty;
        public string CalismaSaatleri { get; set; } = string.Empty;
        public List<string> Hizmetler { get; set; } = new();
    }

    public class UygunHekimDto
    {
        public int VeterinerId { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string UzmanlikAlani { get; set; } = string.Empty;
        public List<string> BosSaatler { get; set; } = new();
    }

    public class AsiDto
    {
        public int Id { get; set; }
        public string AsiAdi { get; set; } = string.Empty;
        public DateTime UygulamaTarihi { get; set; }
        public DateTime? SonrakiTarih { get; set; }
        public bool YaklasiyorMu { get; set; }
    }

    public class PetAsiRaporDto
    {
        public int PetId { get; set; }
        public string PetAdi { get; set; } = string.Empty;
        public string Tur { get; set; } = string.Empty;
        public List<AsiDto> GecmisAsilar { get; set; } = new();
        public List<AsiDto> YaklasanAsilar { get; set; } = new();
    }

    public class HizmetCiroDto
    {
        public int HizmetId { get; set; }
        public string HizmetAdi { get; set; } = string.Empty;
        public int RandevuSayisi { get; set; }
        public decimal ToplamCiro { get; set; }
    }
}