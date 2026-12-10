using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;

namespace VetKlinik.Controllers;

public class PetController : Controller
{
    private static readonly List<Pet> _petler =
    [
        new() { Id = 1, Ad = "Pamuk", Tur = "Kedi", Irk = "Tekir", Kilo = 4.2 },
        new() { Id = 2, Ad = "Karabaş", Tur = "Köpek", Irk = "Golden Retriever", Kilo = 28.5 },
        new() { Id = 3, Ad = "Maviş", Tur = "Kuş", Irk = "Muhabbet Kuşu", Kilo = 0.04 }
    ];

    public IActionResult Index()
    {
        return View(_petler);
    }
}