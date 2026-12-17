using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace VetKlinik.Data
{
    /// <summary>
    /// Uygulama ilk çalıştığında gerekli rolleri ve başlangıç kullanıcılarını
    /// veritabanına ekleyen yardımcı (seed) sınıf.
    /// </summary>
    public static class Kimlik
    {
        public static async Task BaslatAsync(IServiceProvider hizmetler)
        {
            // Program.cs içinde Scoped servislere erişmek için yeni bir scope açılır.
            using var scope = hizmetler.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // 1. Sistemdeki üç temel rolü oluştur (yoksa ekle).
            string[] roller = { "Admin", "Veteriner", "Uye" };
            foreach (var rol in roller)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    await roleManager.CreateAsync(new IdentityRole(rol));
                }
            }

            // 2. Ödevde istenen Admin hesabını oluştur.
            // NOT: Teslimden önce 'ogrencinumarasi' kısmını kendi öğrenci numaranla değiştir.
            const string adminEmail = "g211210375@sakarya.edu.tr";
            const string adminSifre = "sau";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var sonuc = await userManager.CreateAsync(admin, adminSifre);
                if (sonuc.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // 3. Test için örnek bir Veteriner hesabı oluştur ve ilk hekimle (Dr. Ahmet Yılmaz) eşleştir.
            const string vetEmail = "ahmet@vetklinik.com";
            const string vetSifre = "vet123";
            var vetKullanici = await userManager.FindByEmailAsync(vetEmail);
            if (vetKullanici is null)
            {
                vetKullanici = new IdentityUser
                {
                    UserName = vetEmail,
                    Email = vetEmail,
                    EmailConfirmed = true
                };

                var sonuc = await userManager.CreateAsync(vetKullanici, vetSifre);
                if (sonuc.Succeeded)
                {
                    await userManager.AddToRoleAsync(vetKullanici, "Veteriner");
                }
            }

            // Dr. Ahmet Yılmaz kaydının KullaniciId alanını bu kullanıcıyla bağla (kendi randevularını onaylaması için).
            var ahmetHekim = await db.Veterinerler.FirstOrDefaultAsync(v => v.Id == 1);
            if (ahmetHekim is not null && string.IsNullOrEmpty(ahmetHekim.KullaniciId))
            {
                ahmetHekim.KullaniciId = vetKullanici.Id;
                await db.SaveChangesAsync();
            }
        }
    }
}