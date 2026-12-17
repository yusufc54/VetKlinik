using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    [Authorize]
    public class PetController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public PetController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: /Pet
        public async Task<IActionResult> Index()
        {
            var sorgu = _db.Petler.AsQueryable();

            // Admin ve Veteriner tüm hayvanları görür; Üye sadece kendininkileri görür.
            if (!User.IsInRole("Admin") && !User.IsInRole("Veteriner"))
            {
                var userId = _userManager.GetUserId(User);
                sorgu = sorgu.Where(p => p.SahipId == userId);
            }

            var petler = await sorgu.OrderBy(p => p.Ad).ToListAsync();
            return View(petler);
        }

        // GET: /Pet/Ekle
        [HttpGet]
        [Authorize(Roles = "Admin,Uye")]
        public IActionResult Ekle()
        {
            return View(new PetVM());
        }

        // POST: /Pet/Ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Uye")]
        public async Task<IActionResult> Ekle(PetVM girdi)
        {
            if (girdi.DogumTarihi > DateTime.Today)
            {
                ModelState.AddModelError(nameof(girdi.DogumTarihi), "Doğum tarihi bugünden ileri olamaz.");
            }

            if (!ModelState.IsValid)
                return View(girdi);

            var yeniPet = new Pet
            {
                Ad = girdi.Ad,
                Tur = girdi.Tur,
                Irk = girdi.Irk,
                DogumTarihi = girdi.DogumTarihi,
                Kilo = girdi.Kilo!.Value,
                SahipId = _userManager.GetUserId(User)
            };

            _db.Petler.Add(yeniPet);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Evcil hayvan başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Pet/Duzenle/5
        [HttpGet]
        [Authorize(Roles = "Admin,Uye")]
        public async Task<IActionResult> Duzenle(int id)
        {
            var pet = await _db.Petler.FindAsync(id);
            if (pet is null)
                return NotFound();

            // IDOR koruması: Üye başka birinin hayvanını düzenleyemez.
            if (!User.IsInRole("Admin") && pet.SahipId != _userManager.GetUserId(User))
                return Forbid();

            var vm = new PetVM
            {
                Id = pet.Id,
                Ad = pet.Ad,
                Tur = pet.Tur,
                Irk = pet.Irk,
                DogumTarihi = pet.DogumTarihi ?? DateTime.Today,
                Kilo = pet.Kilo
            };

            return View(vm);
        }

        // POST: /Pet/Duzenle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Uye")]
        public async Task<IActionResult> Duzenle(int id, PetVM girdi)
        {
            if (id != girdi.Id)
                return BadRequest();

            if (girdi.DogumTarihi > DateTime.Today)
            {
                ModelState.AddModelError(nameof(girdi.DogumTarihi), "Doğum tarihi bugünden ileri olamaz.");
            }

            if (!ModelState.IsValid)
                return View(girdi);

            var pet = await _db.Petler.FindAsync(id);
            if (pet is null)
                return NotFound();

            if (!User.IsInRole("Admin") && pet.SahipId != _userManager.GetUserId(User))
                return Forbid();

            pet.Ad = girdi.Ad;
            pet.Tur = girdi.Tur;
            pet.Irk = girdi.Irk;
            pet.DogumTarihi = girdi.DogumTarihi;
            pet.Kilo = girdi.Kilo!.Value;

            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Evcil hayvan bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Pet/Sil/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Uye")]
        public async Task<IActionResult> Sil(int id)
        {
            var pet = await _db.Petler.FindAsync(id);
            if (pet is null)
                return NotFound();

            if (!User.IsInRole("Admin") && pet.SahipId != _userManager.GetUserId(User))
                return Forbid();

            _db.Petler.Remove(pet);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Evcil hayvan silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}