using VetKlinik.Models;

namespace VetKlinik.Services;

public class VeterinerServisi : VeterinerServisiArayuz
{
    private static readonly List<Veteriner> _veterinerler =
    [
        new()
        {
            Id = 1,
            AdSoyad = "Vet. Hek. Ahmet Yılmaz",
            UzmanlikAlani = "Küçük Hayvan ve İç Hastalıkları",
            VerebildigiHizmetler = "Genel Muayene, Karma ve Kuduz Aşısı",
            MusaitlikSaatleri = "Hafta içi 09:00 - 17:00",
            DeneyimYili = 8
        },
        new()
        {
            Id = 2,
            AdSoyad = "Vet. Hek. Zeynep Kaya",
            UzmanlikAlani = "Cerrahi ve Ağız-Diş Sağlığı",
            VerebildigiHizmetler = "Genel Muayene, Diş Taşı Temizliği, Kısırlaştırma",
            MusaitlikSaatleri = "Salı - Cumartesi 10:00 - 18:00",
            DeneyimYili = 6
        },
        new()
        {
            Id = 3,
            AdSoyad = "Vet. Hek. Can Demir",
            UzmanlikAlani = "Egzotik Hayvanlar ve Dermatoloji",
            VerebildigiHizmetler = "Kuş ve Egzotik Muayene, Tıraş ve Bakım",
            MusaitlikSaatleri = "Pazartesi - Cuma 11:00 - 18:00",
            DeneyimYili = 5
        }
    ];

    public List<Veteriner> TumunuGetir() => _veterinerler;

    public Veteriner? IdIleGetir(int id) => _veterinerler.FirstOrDefault(v => v.Id == id);
}