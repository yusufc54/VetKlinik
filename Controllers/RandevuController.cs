using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    [Authorize]
    public class RandevuController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public RandevuController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: /Randevu
        public async Task<IActionResult> Index()
        {
            var sorgu = _db.Randevular
                .Include(r => r.Pet)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .AsQueryable();

            var userId = _userManager.GetUserId(User);

            if (User.IsInRole("Veteriner") && !User.IsInRole("Admin"))
            {
                sorgu = sorgu.Where(r => r.Veteriner != null && r.Veteriner.KullaniciId == userId);
            }
            else if (!User.IsInRole("Admin"))
            {
                sorgu = sorgu.Where(r => r.Pet != null && r.Pet.SahipId == userId);
            }

            var randevular = await sorgu
                .OrderByDescending(r => r.RandevuTarihi)
                .ToListAsync();

            return View(randevular);
        }

        // GET: /Randevu/Ekle
        [HttpGet]
        [Authorize(Roles = "Admin,Uye")]
        public async Task<IActionResult> Ekle()
        {
            await SecenekleriDoldurAsync();
            return View(new RandevuEkleVM
            {
                RandevuTarihi = DateTime.Today.AddDays(1).AddHours(10)
            });
        }

        // POST: /Randevu/Ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Uye")]
        public async Task<IActionResult> Ekle(RandevuEkleVM girdi)
        {
            if (girdi.RandevuTarihi.HasValue && girdi.RandevuTarihi.Value <= DateTime.Now)
            {
                ModelState.AddModelError(nameof(girdi.RandevuTarihi), "Randevu tarihi geçmiş bir zaman olamaz.");
            }

            var userId = _userManager.GetUserId(User);
            Pet? pet = null;
            Hizmet? hizmet = null;
            Veteriner? veteriner = null;

            if (girdi.PetId.HasValue)
            {
                pet = await _db.Petler.FindAsync(girdi.PetId.Value);
                if (pet is null)
                {
                    ModelState.AddModelError(nameof(girdi.PetId), "Seçilen evcil hayvan bulunamadı.");
                }
                else if (!User.IsInRole("Admin") && pet.SahipId != userId)
                {
                    return Forbid();
                }
            }

            if (girdi.HizmetId.HasValue)
            {
                hizmet = await _db.Hizmetler.FindAsync(girdi.HizmetId.Value);
                if (hizmet is null)
                {
                    ModelState.AddModelError(nameof(girdi.HizmetId), "Seçilen hizmet bulunamadı.");
                }
            }

            if (girdi.VeterinerId.HasValue)
            {
                veteriner = await _db.Veterinerler
                    .Include(v => v.Hizmetler)
                    .FirstOrDefaultAsync(v => v.Id == girdi.VeterinerId.Value);

                if (veteriner is null)
                {
                    ModelState.AddModelError(nameof(girdi.VeterinerId), "Seçilen veteriner bulunamadı.");
                }
                else if (hizmet is not null && veteriner.Hizmetler.Any() && !veteriner.Hizmetler.Any(h => h.Id == hizmet.Id))
                {
                    ModelState.AddModelError(nameof(girdi.VeterinerId), "Seçilen veteriner bu hizmeti vermiyor.");
                }
            }

            if (veteriner is not null && hizmet is not null && girdi.RandevuTarihi.HasValue && ModelState.IsValid)
            {
                var baslangic = girdi.RandevuTarihi.Value;
                var bitis = baslangic.AddMinutes(hizmet.SureDakika);

                if (baslangic.TimeOfDay < veteriner.BaslangicSaati || bitis.TimeOfDay > veteriner.BitisSaati)
                {
                    ModelState.AddModelError(
                        nameof(girdi.RandevuTarihi),
                        $"Seçilen hekim yalnızca {veteriner.BaslangicSaati:hh\\:mm} - {veteriner.BitisSaati:hh\\:mm} saatleri arasında çalışıyor.");
                }
                else
                {
                    var ayniGunRandevular = await _db.Randevular
                        .Where(r =>
                            r.VeterinerId == veteriner.Id &&
                            r.Durum != RandevuDurumu.Reddedildi &&
                            r.RandevuTarihi.Date == baslangic.Date)
                        .ToListAsync();

                    var cakismaVar = ayniGunRandevular.Any(r =>
                    {
                        var rBas = r.RandevuTarihi;
                        var rBit = r.RandevuTarihi.AddMinutes(r.SureDakika);
                        return baslangic < rBit && bitis > rBas;
                    });

                    if (cakismaVar)
                    {
                        ModelState.AddModelError(
                            nameof(girdi.RandevuTarihi),
                            "Seçilen tarih ve saatte hekimin başka bir randevusu bulunuyor.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                await SecenekleriDoldurAsync();
                return View(girdi);
            }

            var yeniRandevu = new Randevu
            {
                PetId = girdi.PetId!.Value,
                HizmetId = girdi.HizmetId!.Value,
                VeterinerId = girdi.VeterinerId!.Value,
                RandevuTarihi = girdi.RandevuTarihi!.Value,
                SureDakika = hizmet!.SureDakika,
                Ucret = hizmet.Ucret,
                Durum = RandevuDurumu.Bekliyor
            };

            _db.Randevular.Add(yeniRandevu);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Randevunuz oluşturuldu ve onay bekliyor.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Randevu/DurumGuncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> DurumGuncelle(int id, RandevuDurumu yeniDurum)
        {
            var randevu = await _db.Randevular
                .Include(r => r.Veteriner)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu is null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && randevu.Veteriner?.KullaniciId != userId)
                return Forbid();

            randevu.Durum = yeniDurum;
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Randevu durumu güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Randevu/MuayeneNotu/5
        [HttpGet]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> MuayeneNotu(int id)
        {
            var randevu = await _db.Randevular
                .Include(r => r.Pet)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu is null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && randevu.Veteriner?.KullaniciId != userId)
                return Forbid();

            return View(randevu);
        }

        // POST: /Randevu/MuayeneNotu/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> MuayeneNotu(int id, string? muayeneNotu)
        {
            var randevu = await _db.Randevular
                .Include(r => r.Veteriner)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu is null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && randevu.Veteriner?.KullaniciId != userId)
                return Forbid();

            randevu.MuayeneNotu = muayeneNotu;
            randevu.Durum = RandevuDurumu.Tamamlandi;
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Muayene notu kaydedildi ve randevu tamamlandı.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Randevu/Sil/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Uye")]
        public async Task<IActionResult> Sil(int id)
        {
            var randevu = await _db.Randevular
                .Include(r => r.Pet)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu is null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && randevu.Pet?.SahipId != userId)
                return Forbid();

            _db.Randevular.Remove(randevu);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Randevu silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task SecenekleriDoldurAsync()
        {
            var userId = _userManager.GetUserId(User);
            var petSorgu = _db.Petler.AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                petSorgu = petSorgu.Where(p => p.SahipId == userId);
            }

            ViewBag.Petler = await petSorgu
                .OrderBy(p => p.Ad)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.Ad} ({p.Tur})"
                })
                .ToListAsync();

            ViewBag.Hizmetler = await _db.Hizmetler
                .OrderBy(h => h.Ad)
                .Select(h => new SelectListItem
                {
                    Value = h.Id.ToString(),
                    Text = $"{h.Ad} ({h.SureDakika} dk - {h.Ucret:N2} ₺)"
                })
                .ToListAsync();

            ViewBag.Veterinerler = await _db.Veterinerler
                .OrderBy(v => v.AdSoyad)
                .Select(v => new SelectListItem
                {
                    Value = v.Id.ToString(),
                    Text = $"{v.AdSoyad} - {v.UzmanlikAlani}"
                })
                .ToListAsync();
        }
    }
}