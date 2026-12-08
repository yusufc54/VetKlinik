using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;

namespace VetKlinik.Controllers;

public class HizmetController : Controller
{
    private static readonly List<Hizmet> _hizmetler =
    [
        new() { Id = 1, Ad = "Genel Muayene", Aciklama = "Kapsamlı fiziksel kontrol ve genel sağlık değerlendirmesi.", SureDakika = 30, Ucret = 600 },
        new() { Id = 2, Ad = "Karma ve Kuduz Aşısı", Aciklama = "Yıllık koruyucu aşı uygulaması ve aşı karnesi kaydı.", SureDakika = 20, Ucret = 850 },
        new() { Id = 3, Ad = "Diş Taşı Temizliği", Aciklama = "Ultrasonik cihazlarla ağrısız ağız ve diş bakımı.", SureDakika = 45, Ucret = 1500 }
    ];

    
    public IActionResult Index()
    {
        return View(_hizmetler);
    }

    
    public IActionResult Detay(int? id)
    {
        if (id is null or <= 0) return NotFound();

        var hizmet = _hizmetler.FirstOrDefault(h => h.Id == id);
        if (hizmet is null) return NotFound();

        return View(hizmet);
    }
}