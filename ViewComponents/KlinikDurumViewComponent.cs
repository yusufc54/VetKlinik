using Microsoft.AspNetCore.Mvc;

namespace VetKlinik.ViewComponents;

public class KlinikDurumViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var saat = DateTime.Now.Hour;
        bool acikMi = saat >= 9 && saat < 20;
        return View(acikMi);
    }
}