using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;

namespace VetKlinik.Controllers;

public class AsiController : Controller
{
    private static readonly List<AsiKaydi> _asilar =
    [
        new() { Id = 1, HayvanAdi = "Pamuk", AsiAdi = "Karma Aşı", YapildigiTarih = new DateTime(2026, 6, 15), SonrakiDozTarihi = new DateTime(2027, 6, 15) },
        new() { Id = 2, HayvanAdi = "Pamuk", AsiAdi = "Kuduz Aşısı", YapildigiTarih = new DateTime(2026, 8, 10), SonrakiDozTarihi = new DateTime(2027, 8, 10) },
        new() { Id = 3, HayvanAdi = "Karabaş", AsiAdi = "İç-Dış Parazit", YapildigiTarih = new DateTime(2026, 10, 1), SonrakiDozTarihi = new DateTime(2027, 1, 1) }
    ];

    public IActionResult Index()
    {
        return View(_asilar);
    }
}