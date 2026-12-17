using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services
{
    /// <summary>
    /// Randevu müsaitlik ve çakışma hesaplamalarını tek merkezde tutan servis sınıfı.
    /// </summary>
    public class RandevuServisi : IRandevuServisi
    {
        private readonly ApplicationDbContext _db;

        public RandevuServisi(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<(int VeterinerId, string VeterinerAdi, DateTime Baslangic)>> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih)
        {
            var sonuc = new List<(int VeterinerId, string VeterinerAdi, DateTime Baslangic)>();

            var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
            if (hizmet is null)
                return sonuc;

            var gun = tarih.Date;
            var ertesiGun = gun.AddDays(1);

            // Tüm veterinerleri getir (ileride N-N hizmet filtresi de eklenebilir).
            var veterinerler = await _db.Veterinerler
                .Include(v => v.Hizmetler)
                .ToListAsync();

            // O günkü reddedilmemiş tüm randevuları tek sorguda çek (N+1 problemini önlemek için).
            var gununRandevulari = await _db.Randevular
                .Where(r => r.RandevuTarihi >= gun
                         && r.RandevuTarihi < ertesiGun
                         && r.Durum != RandevuDurumu.Reddedildi)
                .ToListAsync();

            foreach (var vet in veterinerler)
            {
                // Eğer hekime özel hizmetler atanmışsa sadece bu hizmeti verenleri dahil et.
                if (vet.Hizmetler.Count > 0 && !vet.Hizmetler.Any(h => h.Id == hizmetId))
                    continue;

                var baslangic = gun.Add(vet.BaslangicSaati);
                var mesaiBitis = gun.Add(vet.BitisSaati);

                // Mesai aralığını 30 dakikalık dilimler halinde tara.
                while (baslangic.AddMinutes(hizmet.SureDakika) <= mesaiBitis)
                {
                    var bitis = baslangic.AddMinutes(hizmet.SureDakika);

                    // Çakışma formülü: (A.Baslangic < B.Bitis) && (A.Bitis > B.Baslangic)
                    bool cakismaVar = gununRandevulari.Any(r =>
                        r.VeterinerId == vet.Id &&
                        baslangic < r.RandevuTarihi.AddMinutes(r.SureDakika) &&
                        bitis > r.RandevuTarihi);

                    if (!cakismaVar)
                    {
                        sonuc.Add((vet.Id, vet.AdSoyad, baslangic));
                    }

                    baslangic = baslangic.AddMinutes(30);
                }
            }

            return sonuc;
        }

        public async Task<(bool Basarili, string Mesaj, Randevu? Randevu)> RandevuOlusturAsync(
            int petId,
            int hizmetId,
            int veterinerId,
            DateTime baslangic)
        {
            var pet = await _db.Petler.FindAsync(petId);
            if (pet is null)
                return (false, "Seçilen evcil hayvan bulunamadı.", null);

            var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
            if (hizmet is null)
                return (false, "Seçilen hizmet bulunamadı.", null);

            var vet = await _db.Veterinerler.FindAsync(veterinerId);
            if (vet is null)
                return (false, "Seçilen veteriner hekim bulunamadı.", null);

            var bitis = baslangic.AddMinutes(hizmet.SureDakika);

            // 1. Mesai saati kontrolü
            if (baslangic.TimeOfDay < vet.BaslangicSaati || bitis.TimeOfDay > vet.BitisSaati)
            {
                return (false,
                    $"{vet.AdSoyad} yalnızca {vet.BaslangicSaati:hh\\:mm} - {vet.BitisSaati:hh\\:mm} saatleri arasında çalışmaktadır.",
                    null);
            }

            // 2. Önceki randevularla süre dahil çakışma kontrolü (Reddedilenler hariç)
            var gun = baslangic.Date;
            var ertesiGun = gun.AddDays(1);

            var vetRandevulari = await _db.Randevular
                .Where(r => r.VeterinerId == veterinerId
                         && r.RandevuTarihi >= gun
                         && r.RandevuTarihi < ertesiGun
                         && r.Durum != RandevuDurumu.Reddedildi)
                .ToListAsync();

            var cakisan = vetRandevulari.FirstOrDefault(r =>
                baslangic < r.RandevuTarihi.AddMinutes(r.SureDakika) &&
                bitis > r.RandevuTarihi);

            if (cakisan is not null)
            {
                return (false,
                    $"Seçilen saat ({baslangic:HH:mm}-{bitis:HH:mm}), {cakisan.RandevuTarihi:HH:mm} saatindeki başka bir randevu ile çakışmaktadır.",
                    null);
            }

            // 3. Randevuyu 'Bekliyor' durumunda oluştur; süre ve ücreti o anki hizmetten kopyala.
            var yeniRandevu = new Randevu
            {
                PetId = petId,
                HizmetId = hizmetId,
                VeterinerId = veterinerId,
                RandevuTarihi = baslangic,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret,
                Durum = RandevuDurumu.Bekliyor
            };

            _db.Randevular.Add(yeniRandevu);
            await _db.SaveChangesAsync();

            return (true, "Randevu talebiniz 'Bekliyor' durumunda oluşturuldu.", yeniRandevu);
        }
    }
}