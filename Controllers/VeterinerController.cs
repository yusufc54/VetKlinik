using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

public class VeterinerController : Controller
{
    private readonly VeterinerServisiArayuz _veterinerServisi;
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public VeterinerController(
        VeterinerServisiArayuz veterinerServisi,
        ApplicationDbContext db,
        UserManager<IdentityUser> userManager)
    {
        _veterinerServisi = veterinerServisi;
        _db = db;
        _userManager = userManager;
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

    // GET: /Veteriner/Ekle
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Ekle()
    {
        var vm = new VeterinerVM
        {
            TumHizmetler = await HizmetSecenekleriniGetirAsync()
        };
        return View(vm);
    }

    // POST: /Veteriner/Ekle
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Ekle(VeterinerVM girdi)
    {
        if (girdi.BitisSaati <= girdi.BaslangicSaati)
        {
            ModelState.AddModelError(nameof(girdi.BitisSaati), "Bitiş saati başlangıç saatinden sonra olmalıdır.");
        }

        if (!ModelState.IsValid)
        {
            girdi.TumHizmetler = await HizmetSecenekleriniGetirAsync();
            return View(girdi);
        }

        var (basarili, olusturulanKullaniciId) = await VeterinerHesabiOlusturAsync(girdi);
        if (!basarili)
        {
            girdi.TumHizmetler = await HizmetSecenekleriniGetirAsync();
            return View(girdi);
        }

        var seciliHizmetler = await _db.Hizmetler
            .Where(h => girdi.SeciliHizmetIdleri.Contains(h.Id))
            .ToListAsync();

        var yeniVeteriner = new Veteriner
        {
            AdSoyad = girdi.AdSoyad,
            UzmanlikAlani = girdi.UzmanlikAlani,
            BaslangicSaati = girdi.BaslangicSaati,
            BitisSaati = girdi.BitisSaati,
            KullaniciId = olusturulanKullaniciId,
            Hizmetler = seciliHizmetler
        };

        _db.Veterinerler.Add(yeniVeteriner);
        await _db.SaveChangesAsync();

        TempData["Mesaj"] = olusturulanKullaniciId is not null
            ? "Veteriner hekim ve giriş hesabı başarıyla oluşturuldu."
            : "Veteriner hekim başarıyla eklendi.";

        return RedirectToAction("Index", "Admin");
    }

    // GET: /Veteriner/Duzenle/5
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Duzenle(int id)
    {
        var vet = await _db.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vet is null)
            return NotFound();

        string? mevcutEmail = null;
        if (!string.IsNullOrEmpty(vet.KullaniciId))
        {
            var kullanici = await _userManager.FindByIdAsync(vet.KullaniciId);
            mevcutEmail = kullanici?.Email;
        }

        var vm = new VeterinerVM
        {
            Id = vet.Id,
            AdSoyad = vet.AdSoyad,
            UzmanlikAlani = vet.UzmanlikAlani,
            BaslangicSaati = vet.BaslangicSaati,
            BitisSaati = vet.BitisSaati,
            MevcutHesapEmail = mevcutEmail,
            SeciliHizmetIdleri = vet.Hizmetler.Select(h => h.Id).ToList(),
            TumHizmetler = await HizmetSecenekleriniGetirAsync()
        };

        return View(vm);
    }

    // POST: /Veteriner/Duzenle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Duzenle(int id, VeterinerVM girdi)
    {
        if (id != girdi.Id)
            return BadRequest();

        if (girdi.BitisSaati <= girdi.BaslangicSaati)
        {
            ModelState.AddModelError(nameof(girdi.BitisSaati), "Bitiş saati başlangıç saatinden sonra olmalıdır.");
        }

        var vet = await _db.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vet is null)
            return NotFound();

        string? mevcutEmail = null;
        if (!string.IsNullOrEmpty(vet.KullaniciId))
        {
            var kullanici = await _userManager.FindByIdAsync(vet.KullaniciId);
            mevcutEmail = kullanici?.Email;
        }

        if (!ModelState.IsValid)
        {
            girdi.MevcutHesapEmail = mevcutEmail;
            girdi.TumHizmetler = await HizmetSecenekleriniGetirAsync();
            return View(girdi);
        }

        // Hekimin henüz giriş hesabı yoksa ve formda e-posta/şifre girildiyse yeni hesap açıp bağla
        if (string.IsNullOrEmpty(vet.KullaniciId))
        {
            var (basarili, yeniKullaniciId) = await VeterinerHesabiOlusturAsync(girdi);
            if (!basarili)
            {
                girdi.MevcutHesapEmail = mevcutEmail;
                girdi.TumHizmetler = await HizmetSecenekleriniGetirAsync();
                return View(girdi);
            }

            if (yeniKullaniciId is not null)
                vet.KullaniciId = yeniKullaniciId;
        }

        vet.AdSoyad = girdi.AdSoyad;
        vet.UzmanlikAlani = girdi.UzmanlikAlani;
        vet.BaslangicSaati = girdi.BaslangicSaati;
        vet.BitisSaati = girdi.BitisSaati;

        // N-N hizmet atamalarını güncelle
        vet.Hizmetler.Clear();
        var seciliHizmetler = await _db.Hizmetler
            .Where(h => girdi.SeciliHizmetIdleri.Contains(h.Id))
            .ToListAsync();
        vet.Hizmetler.AddRange(seciliHizmetler);

        await _db.SaveChangesAsync();

        TempData["Mesaj"] = "Veteriner hekim bilgileri ve hizmetleri güncellendi.";
        return RedirectToAction("Index", "Admin");
    }

    // POST: /Veteriner/Sil/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Sil(int id)
    {
        var vet = await _db.Veterinerler.FindAsync(id);
        if (vet is null)
            return NotFound();

        var randevuVarMi = await _db.Randevular.AnyAsync(r => r.VeterinerId == id);
        if (randevuVarMi)
        {
            TempData["Hata"] = "Bu hekime bağlı randevular bulunduğu için silinemez.";
            return RedirectToAction("Index", "Admin");
        }

        _db.Veterinerler.Remove(vet);
        await _db.SaveChangesAsync();

        TempData["Mesaj"] = "Veteriner hekim silindi.";
        return RedirectToAction("Index", "Admin");
    }

    private async Task<(bool Basarili, string? KullaniciId)> VeterinerHesabiOlusturAsync(VeterinerVM girdi)
    {
        if (string.IsNullOrWhiteSpace(girdi.Email) && string.IsNullOrWhiteSpace(girdi.Sifre))
            return (true, null);

        if (string.IsNullOrWhiteSpace(girdi.Email) || string.IsNullOrWhiteSpace(girdi.Sifre))
        {
            ModelState.AddModelError(string.Empty, "Hesap oluşturmak için hem e-posta hem şifre girilmelidir.");
            return (false, null);
        }

        var yeniKullanici = new IdentityUser
        {
            UserName = girdi.Email.Trim(),
            Email = girdi.Email.Trim(),
            EmailConfirmed = true
        };

        var kimlikSonuc = await _userManager.CreateAsync(yeniKullanici, girdi.Sifre);
        if (!kimlikSonuc.Succeeded)
        {
            foreach (var hata in kimlikSonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);

            return (false, null);
        }

        await _userManager.AddToRoleAsync(yeniKullanici, "Veteriner");
        return (true, yeniKullanici.Id);
    }

    private async Task<List<SelectListItem>> HizmetSecenekleriniGetirAsync()
    {
        return await _db.Hizmetler
            .OrderBy(h => h.Ad)
            .Select(h => new SelectListItem
            {
                Value = h.Id.ToString(),
                Text = $"{h.Ad} ({h.SureDakika} dk)"
            })
            .ToListAsync();
    }
}