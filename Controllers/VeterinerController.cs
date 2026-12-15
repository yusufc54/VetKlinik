using Microsoft.AspNetCore.Mvc;
using VetKlinik.Services;

namespace VetKlinik.Controllers;

public class VeterinerController : Controller
{
    private readonly VeterinerServisiArayuz _veterinerServisi;

    public VeterinerController(VeterinerServisiArayuz veterinerServisi)
    {
        _veterinerServisi = veterinerServisi;
    }

    public IActionResult Index()
    {
        var veterinerler = _veterinerServisi.TumunuGetir();
        return View(veterinerler);
    }

    public IActionResult Detay(int? id)
    {
        if (id is null or <= 0)
            return NotFound();

        var veteriner = _veterinerServisi.IdIleGetir(id.Value);
        if (veteriner is null)
            return NotFound();

        return View(veteriner);
    }
}