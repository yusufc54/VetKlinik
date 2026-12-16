using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;

namespace VetKlinik.Controllers;

public class RandevuController : Controller
{
    private static readonly List<Randevu> _randevular =
    [
        new() { Id = 1, HayvanAdi = "Pamuk", HizmetAdi = "Genel Muayene", VeterinerAdi = "Vet. Hek. Ahmet Yılmaz", RandevuTarihi = new DateTime(2026, 12, 15, 10, 0, 0), Durum = "Onaylandı" },
        new() { Id = 2, HayvanAdi = "Karabaş", HizmetAdi = "Karma ve Kuduz Aşısı", VeterinerAdi = "Vet. Hek. Zeynep Kaya", RandevuTarihi = new DateTime(2026, 12, 16, 14, 30, 0), Durum = "Bekliyor" }
    ];

    public IActionResult Index(string? veterinerAdi)
    {
        var liste = _randevular;

        if (!string.IsNullOrWhiteSpace(veterinerAdi))
        {
            liste = _randevular
                .Where(r => r.VeterinerAdi == veterinerAdi)
                .ToList();
        }

        ViewBag.SeciliVeteriner = veterinerAdi;
        return View(liste);
    }

    [HttpPost]
    public IActionResult DurumGuncelle(int id, string yeniDurum)
    {
        var randevu = _randevular.FirstOrDefault(r => r.Id == id);
        if (randevu is not null && (yeniDurum == "Onaylandı" || yeniDurum == "Reddedildi"))
        {
            randevu.Durum = yeniDurum;
        }

        return RedirectToAction("Index");
    }
}