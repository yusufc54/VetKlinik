using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    [Authorize]
    public class RandevuController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly KlinikServisi _klinikServisi;

        public RandevuController(
            ApplicationDbContext db,
            UserManager<IdentityUser> userManager,
            KlinikServisi klinikServisi)
        {
            _db = db;
            _userManager = userManager;
            _klinikServisi = klinikServisi;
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
        [Authorize(Roles = "Admin,Veteriner,Uye")]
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
        [Authorize(Roles = "Admin,Veteriner,Uye")]
        public async Task<IActionResult> Ekle(RandevuEkleVM girdi)
        {
            bool yeniPetGirildi = !string.IsNullOrWhiteSpace(girdi.YeniPetAd)
                                  || !string.IsNullOrWhiteSpace(girdi.YeniPetTur)
                                  || !string.IsNullOrWhiteSpace(girdi.YeniPetIrk)
                                  || girdi.YeniPetDogumTarihi.HasValue
                                  || girdi.YeniPetKilo.HasValue;

            // Kayıtlı hayvan seçilmediyse veya yeni hayvan alanlarından biri doldurulduysa yeni hayvan kaydı oluştur.
            bool yeniPetOlusturulacak = !girdi.PetId.HasValue || yeniPetGirildi;

            if (!girdi.PetId.HasValue && !yeniPetGirildi)
            {
                ModelState.AddModelError(nameof(girdi.PetId), "Kayıtlı bir evcil hayvan seçin veya aşağıdan yeni hayvan bilgisi girin.");
            }
            else if (yeniPetOlusturulacak &&
                     (string.IsNullOrWhiteSpace(girdi.YeniPetAd) || string.IsNullOrWhiteSpace(girdi.YeniPetTur)))
            {
                ModelState.AddModelError(string.Empty, "Yeni evcil hayvan eklemek için en az Hayvan Adı ve Tür alanlarını doldurmalısınız.");
            }

            if (girdi.YeniPetDogumTarihi.HasValue && girdi.YeniPetDogumTarihi.Value > DateTime.Today)
            {
                ModelState.AddModelError(nameof(girdi.YeniPetDogumTarihi), "Doğum tarihi bugünden ileri olamaz.");
            }

            if (!ModelState.IsValid)
            {
                await SecenekleriDoldurAsync();
                return View(girdi);
            }

            var userId = _userManager.GetUserId(User);
            int seciliPetId;

            if (!yeniPetOlusturulacak && girdi.PetId.HasValue)
            {
                seciliPetId = girdi.PetId.Value;
            }
            else
            {
                // Yeni hayvan bilgisini randevu esnasında otomatik kaydet.
                var yeniPet = new Pet
                {
                    Ad = girdi.YeniPetAd!.Trim(),
                    Tur = girdi.YeniPetTur!.Trim(),
                    Irk = string.IsNullOrWhiteSpace(girdi.YeniPetIrk) ? null : girdi.YeniPetIrk.Trim(),
                    DogumTarihi = girdi.YeniPetDogumTarihi,
                    Kilo = girdi.YeniPetKilo,
                    SahipId = userId
                };

                _db.Petler.Add(yeniPet);
                await _db.SaveChangesAsync();
                seciliPetId = yeniPet.Id;
            }

            var sahipId = (User.IsInRole("Admin") || User.IsInRole("Veteriner"))
                ? null
                : userId;

            var sonuc = await _klinikServisi.RandevuOlusturAsync(
                seciliPetId,
                girdi.HizmetId!.Value,
                girdi.VeterinerId!.Value,
                girdi.RandevuTarihi!.Value,
                sahipId);

            if (!sonuc.Basarili)
            {
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                await SecenekleriDoldurAsync();
                return View(girdi);
            }

            TempData["Mesaj"] = sonuc.Mesaj;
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

            if (!User.IsInRole("Admin") && !User.IsInRole("Veteriner"))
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