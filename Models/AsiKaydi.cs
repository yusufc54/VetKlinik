namespace VetKlinik.Models;

public class AsiKaydi
{
    public int Id { get; set; }
    public string HayvanAdi { get; set; } = string.Empty;
    public string AsiAdi { get; set; } = string.Empty;
    public DateTime YapildigiTarih { get; set; }
    public DateTime SonrakiDozTarihi { get; set; }
}