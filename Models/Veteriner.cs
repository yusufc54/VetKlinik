namespace VetKlinik.Models;

public class Veteriner
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string VerebildigiHizmetler { get; set; } = string.Empty;
    public string MusaitlikSaatleri { get; set; } = string.Empty;
    public int DeneyimYili { get; set; }
}