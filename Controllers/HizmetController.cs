using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    public class HizmetController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HizmetController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Hizmet (Herkese açık)
        public async Task<IActionResult> Index()
        {
            var hizmetler = await _db.Hizmetler
                .OrderBy(h => h.Id)
                .ToListAsync();

            return View(hizmetler);
        }

        // GET: /Hizmet/Detay/4 (Herkese açık)
        public async Task<IActionResult> Detay(int id)
        {
            var hizmet = await _db.Hizmetler
                .Include(h => h.Veterinerler)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hizmet is null)
                return NotFound();

            return View(hizmet);
        }

        // GET: /Hizmet/Ekle
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Ekle()
        {
            return View(new HizmetVM());
        }

        // POST: /Hizmet/Ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Ekle(HizmetVM girdi)
        {
            if (!ModelState.IsValid)
                return View(girdi);

            var hizmet = new Hizmet
            {
                Ad = girdi.Ad,
                Aciklama = girdi.Aciklama,
                SureDakika = girdi.SureDakika ?? 0,
                Ucret = girdi.Ucret ?? 0m
            };

            _db.Hizmetler.Add(hizmet);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Hizmet eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Hizmet/Duzenle/5
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Duzenle(int id)
        {
            var hizmet = await _db.Hizmetler.FindAsync(id);
            if (hizmet is null)
                return NotFound();

            var vm = new HizmetVM
            {
                Id = hizmet.Id,
                Ad = hizmet.Ad,
                Aciklama = hizmet.Aciklama,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret
            };

            return View(vm);
        }

        // POST: /Hizmet/Duzenle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Duzenle(int id, HizmetVM girdi)
        {
            if (id != girdi.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(girdi);

            var mevcut = await _db.Hizmetler.FindAsync(id);
            if (mevcut is null)
                return NotFound();

            mevcut.Ad = girdi.Ad;
            mevcut.Aciklama = girdi.Aciklama;
            mevcut.SureDakika = girdi.SureDakika ?? 0;
            mevcut.Ucret = girdi.Ucret ?? 0m;

            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Hizmet güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Hizmet/Sil/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Sil(int id)
        {
            var hizmet = await _db.Hizmetler.FindAsync(id);
            if (hizmet is null)
                return NotFound();

            bool bagliRandevuVar = await _db.Randevular.AnyAsync(r => r.HizmetId == id);
            if (bagliRandevuVar)
            {
                TempData["Hata"] = "Bu hizmete bağlı randevular bulunduğu için silinemez.";
                return RedirectToAction(nameof(Index));
            }

            _db.Hizmetler.Remove(hizmet);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Hizmet silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}