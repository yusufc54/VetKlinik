using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    /// <summary>
    /// Üyelik işlemlerini (Kayıt, Giriş, Çıkış, Yetkisiz Erişim) yöneten controller.
    /// </summary>
    public class HesapController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public HesapController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /Hesap/Giris
        [HttpGet]
        public IActionResult Giris(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new GirisVM());
        }

        // POST: /Hesap/Giris
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(GirisVM girdi, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(girdi);

            var sonuc = await _signInManager.PasswordSignInAsync(
                girdi.Email,
                girdi.Sifre,
                girdi.BeniHatirla,
                lockoutOnFailure: false);

            if (sonuc.Succeeded)
            {
                // Güvenlik: Açık yönlendirme (Open Redirect) saldırısını önlemek için Url.IsLocalUrl kontrolü yapılır.
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(girdi);
        }

        // GET: /Hesap/Kayit
        [HttpGet]
        public IActionResult Kayit()
        {
            return View(new KayitVM());
        }

        // POST: /Hesap/Kayit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kayit(KayitVM girdi)
        {
            if (!ModelState.IsValid)
                return View(girdi);

            var yeniKullanici = new IdentityUser
            {
                UserName = girdi.Email,
                Email = girdi.Email,
                EmailConfirmed = true
            };

            var sonuc = await _userManager.CreateAsync(yeniKullanici, girdi.Sifre);
            if (sonuc.Succeeded)
            {
                // Kayıt olan her yeni kullanıcı otomatik olarak "Uye" (hayvan sahibi) rolü alır.
                await _userManager.AddToRoleAsync(yeniKullanici, "Uye");
                await _signInManager.SignInAsync(yeniKullanici, isPersistent: false);

                TempData["Mesaj"] = "Kaydınız başarıyla oluşturuldu.";
                return RedirectToAction("Index", "Home");
            }

            // Identity tarafından dönen hataları (ör. aynı e-posta zaten kayıtlı) forma ekle.
            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError(string.Empty, hata.Description);
            }

            return View(girdi);
        }

        // POST: /Hesap/Cikis (Çıkış işlemi CSRF güvenliği için POST olmalıdır.)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // GET: /Hesap/Yasak (Yetkisiz rol erişimlerinde gösterilecek sayfa)
        [HttpGet]
        public IActionResult Yasak()
        {
            return View();
        }
    }
}