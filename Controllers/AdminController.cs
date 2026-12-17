using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: /Admin
        public async Task<IActionResult> Index()
        {
            var hizmetler = await _db.Hizmetler
                .OrderBy(h => h.Ad)
                .ToListAsync();

            var veterinerler = await _db.Veterinerler
                .Include(v => v.Hizmetler)
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();

            var petler = await _db.Petler
                .OrderBy(p => p.Ad)
                .ToListAsync();

            var asilar = await _db.AsiKayitlari
                .Include(a => a.Pet)
                .OrderByDescending(a => a.UygulamaTarihi)
                .ToListAsync();

            var randevular = await _db.Randevular
                .Include(r => r.Pet)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .OrderByDescending(r => r.RandevuTarihi)
                .ToListAsync();

            var bekleyenRandevular = randevular
                .Where(r => r.Durum == RandevuDurumu.Bekliyor)
                .OrderBy(r => r.RandevuTarihi)
                .ToList();

            ViewBag.ToplamUye = await _userManager.Users.CountAsync();
            ViewBag.ToplamPet = petler.Count;
            ViewBag.ToplamHizmet = hizmetler.Count;
            ViewBag.ToplamVeteriner = veterinerler.Count;
            ViewBag.BekleyenRandevuSayisi = bekleyenRandevular.Count;

            ViewBag.Hizmetler = hizmetler;
            ViewBag.Veterinerler = veterinerler;
            ViewBag.Petler = petler;
            ViewBag.Asilar = asilar;
            ViewBag.TumRandevular = randevular;

            return View(bekleyenRandevular);
        }
    }
}