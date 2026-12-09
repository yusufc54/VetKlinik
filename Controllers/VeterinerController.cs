using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;

namespace VetKlinik.Controllers;

public class VeterinerController : Controller
{
    private static readonly List<Veteriner> _veterinerler =
    [
        new() { Id = 1, AdSoyad = "Vet. Hek. Ahmet Yılmaz", UzmanlikAlani = "Küçük Hayvan & Dahiliye", CalismaSaatleri = "09:00 - 17:00" },
        new() { Id = 2, AdSoyad = "Vet. Hek. Zeynep Kaya", UzmanlikAlani = "Cerrahi & Ortopedi", CalismaSaatleri = "10:00 - 18:00" },
        new() { Id = 3, AdSoyad = "Vet. Hek. Mert Demir", UzmanlikAlani = "Egzotik Hayvanlar", CalismaSaatleri = "12:00 - 20:00" }
    ];

    public IActionResult Index()
    {
        return View(_veterinerler);
    }

    public IActionResult Detay(int? id)
    {
        if (id is null or <= 0) return NotFound();

        var vet = _veterinerler.FirstOrDefault(v => v.Id == id);
        if (vet is null) return NotFound();

        return View(vet);
    }
}