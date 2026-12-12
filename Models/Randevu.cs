namespace VetKlinik.Models;

public class Randevu
{
    public int Id { get; set; }
    public string HayvanAdi { get; set; } = string.Empty;
    public string HizmetAdi { get; set; } = string.Empty;
    public string VeterinerAdi { get; set; } = string.Empty;
    public DateTime RandevuTarihi { get; set; }
    public string Durum { get; set; } = "Bekliyor";
    public string? MuayeneNotu { get; set; }
}