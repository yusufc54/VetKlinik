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
    public class AsiController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public AsiController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: /Asi
        public async Task<IActionResult> Index()
        {
            var sorgu = _db.AsiKayitlari
                .Include(a => a.Pet)
                .AsQueryable();

            // Üye yalnızca kendi evcil hayvanlarının aşı kayıtlarını görebilir (IDOR koruması).
            if (!User.IsInRole("Admin") && !User.IsInRole("Veteriner"))
            {
                var userId = _userManager.GetUserId(User);
                sorgu = sorgu.Where(a => a.Pet != null && a.Pet.SahipId == userId);
            }

            var kayitlar = await sorgu
                .OrderByDescending(a => a.UygulamaTarihi)
                .ToListAsync();

            return View(kayitlar);
        }

        // GET: /Asi/Ekle
        [HttpGet]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Ekle()
        {
            var vm = new AsiVM
            {
                PetListesi = await PetSecenekleriniGetirAsync()
            };
            return View(vm);
        }

        // POST: /Asi/Ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Ekle(AsiVM girdi)
        {
            if (girdi.SonrakiTarih.HasValue && girdi.SonrakiTarih.Value <= girdi.UygulamaTarihi)
            {
                ModelState.AddModelError(nameof(girdi.SonrakiTarih), "Bir sonraki doz tarihi uygulama tarihinden sonra olmalıdır.");
            }

            if (!ModelState.IsValid)
            {
                girdi.PetListesi = await PetSecenekleriniGetirAsync();
                return View(girdi);
            }

            var yeniAsi = new AsiKaydi
            {
                PetId = girdi.PetId,
                AsiAdi = girdi.AsiAdi,
                UygulamaTarihi = girdi.UygulamaTarihi,
                SonrakiTarih = girdi.SonrakiTarih
            };

            _db.AsiKayitlari.Add(yeniAsi);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Aşı kaydı başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Asi/Duzenle/5
        [HttpGet]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Duzenle(int id)
        {
            var asi = await _db.AsiKayitlari.FindAsync(id);
            if (asi is null)
                return NotFound();

            var vm = new AsiVM
            {
                Id = asi.Id,
                PetId = asi.PetId,
                AsiAdi = asi.AsiAdi,
                UygulamaTarihi = asi.UygulamaTarihi,
                SonrakiTarih = asi.SonrakiTarih,
                PetListesi = await PetSecenekleriniGetirAsync()
            };

            return View(vm);
        }

        // POST: /Asi/Duzenle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Duzenle(int id, AsiVM girdi)
        {
            if (id != girdi.Id)
                return BadRequest();

            if (girdi.SonrakiTarih.HasValue && girdi.SonrakiTarih.Value <= girdi.UygulamaTarihi)
            {
                ModelState.AddModelError(nameof(girdi.SonrakiTarih), "Bir sonraki doz tarihi uygulama tarihinden sonra olmalıdır.");
            }

            if (!ModelState.IsValid)
            {
                girdi.PetListesi = await PetSecenekleriniGetirAsync();
                return View(girdi);
            }

            var asi = await _db.AsiKayitlari.FindAsync(id);
            if (asi is null)
                return NotFound();

            asi.PetId = girdi.PetId;
            asi.AsiAdi = girdi.AsiAdi;
            asi.UygulamaTarihi = girdi.UygulamaTarihi;
            asi.SonrakiTarih = girdi.SonrakiTarih;

            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Aşı kaydı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Asi/Sil/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Sil(int id)
        {
            var asi = await _db.AsiKayitlari.FindAsync(id);
            if (asi is null)
                return NotFound();

            _db.AsiKayitlari.Remove(asi);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Aşı kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> PetSecenekleriniGetirAsync()
        {
            return await _db.Petler
                .OrderBy(p => p.Ad)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.Ad} ({p.Tur})"
                })
                .ToListAsync();
        }
    }
}