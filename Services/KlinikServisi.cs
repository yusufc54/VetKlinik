using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.DTOs;
using VetKlinik.Models;

namespace VetKlinik.Services
{
    public class KlinikServisi
    {
        private readonly ApplicationDbContext _db;

        public KlinikServisi(ApplicationDbContext db)
        {
            _db = db;
        }

        // 1. Tüm veteriner hekimleri DTO olarak getirir
        public async Task<List<VeterinerDto>> TumVeterinerleriGetirAsync()
        {
            return await _db.Veterinerler
                .Include(v => v.Hizmetler)
                .OrderBy(v => v.AdSoyad)
                .Select(v => new VeterinerDto
                {
                    Id = v.Id,
                    AdSoyad = v.AdSoyad,
                    UzmanlikAlani = v.UzmanlikAlani,
                    CalismaSaatleri = $"{v.BaslangicSaati:hh\\:mm} - {v.BitisSaati:hh\\:mm}",
                    Hizmetler = v.Hizmetler.Select(h => h.Ad).ToList()
                })
                .ToListAsync();
        }

        // 2. Belirli bir tarihte, seçilen hizmet için uygun hekim ve boş saatleri getirir
        public async Task<List<UygunHekimDto>?> UygunHekimleriGetirAsync(int hizmetId, DateTime tarih)
        {
            var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
            if (hizmet is null)
                return null;

            var hekimler = await _db.Veterinerler
                .Include(v => v.Hizmetler)
                .Where(v => !v.Hizmetler.Any() || v.Hizmetler.Any(h => h.Id == hizmetId))
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();

            var gunRandevulari = await _db.Randevular
                .Where(r => r.RandevuTarihi.Date == tarih.Date && r.Durum != RandevuDurumu.Reddedildi)
                .ToListAsync();

            var sonuc = new List<UygunHekimDto>();

            foreach (var v in hekimler)
            {
                var bosSaatler = new List<string>();
                var slot = tarih.Date.Add(v.BaslangicSaati);
                var mesaiBitis = tarih.Date.Add(v.BitisSaati);

                while (slot.AddMinutes(hizmet.SureDakika) <= mesaiBitis)
                {
                    var slotBitis = slot.AddMinutes(hizmet.SureDakika);
                    var cakismaVar = gunRandevulari.Any(r =>
                        r.VeterinerId == v.Id &&
                        slot < r.RandevuTarihi.AddMinutes(r.SureDakika) &&
                        slotBitis > r.RandevuTarihi);

                    if (!cakismaVar && slot > DateTime.Now)
                    {
                        bosSaatler.Add(slot.ToString("HH:mm"));
                    }

                    slot = slot.AddMinutes(hizmet.SureDakika);
                }

                if (bosSaatler.Count > 0)
                {
                    sonuc.Add(new UygunHekimDto
                    {
                        VeterinerId = v.Id,
                        AdSoyad = v.AdSoyad,
                        UzmanlikAlani = v.UzmanlikAlani,
                        BosSaatler = bosSaatler
                    });
                }
            }

            return sonuc;
        }

        // 3. Pet ID ile aşı geçmişi ve yaklaşan aşıları getirir
        public async Task<PetAsiRaporDto?> PetAsiTakvimiGetirAsync(int petId)
        {
            var pet = await _db.Petler.FindAsync(petId);
            if (pet is null)
                return null;

            return await AsiRaporuOlusturAsync(pet);
        }

        // 4. Hayvan adına göre aşı takvimi getirir (MCP için, opsiyonel sahip filtresiyle)
        public async Task<PetAsiRaporDto?> AsiTakvimiAdaGoreGetirAsync(string hayvanAdi, string? sahipId = null)
        {
            var sorgu = _db.Petler.Where(p => p.Ad.ToLower() == hayvanAdi.Trim().ToLower());
            if (!string.IsNullOrEmpty(sahipId))
            {
                sorgu = sorgu.Where(p => p.SahipId == sahipId);
            }

            var pet = await sorgu.FirstOrDefaultAsync();
            if (pet is null)
                return null;

            return await AsiRaporuOlusturAsync(pet);
        }

        // 5. Ortak randevu oluşturma iş kuralı (MCP'den çağrıldığında çakışma nedenini döner)
        public async Task<(bool Basarili, string Mesaj, int? RandevuId)> RandevuOlusturAsync(
            int petId,
            int hizmetId,
            int veterinerId,
            DateTime randevuTarihi,
            string? sahipId = null)
        {
            if (randevuTarihi <= DateTime.Now)
                return (false, "Randevu tarihi geçmiş bir zaman olamaz.", null);

            var pet = await _db.Petler.FindAsync(petId);
            if (pet is null)
                return (false, "Seçilen evcil hayvan bulunamadı.", null);

            if (!string.IsNullOrEmpty(sahipId) && pet.SahipId != sahipId)
                return (false, "Bu evcil hayvan size ait olmadığı için randevu oluşturamazsınız.", null);

            var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
            if (hizmet is null)
                return (false, "Seçilen hizmet bulunamadı.", null);

            var veteriner = await _db.Veterinerler
                .Include(v => v.Hizmetler)
                .FirstOrDefaultAsync(v => v.Id == veterinerId);

            if (veteriner is null)
                return (false, "Seçilen veteriner hekim bulunamadı.", null);

            if (veteriner.Hizmetler.Any() && !veteriner.Hizmetler.Any(h => h.Id == hizmet.Id))
                return (false, $"{veteriner.AdSoyad} seçilen '{hizmet.Ad}' hizmetini vermiyor.", null);

            var baslangic = randevuTarihi;
            var bitis = baslangic.AddMinutes(hizmet.SureDakika);

            if (baslangic.TimeOfDay < veteriner.BaslangicSaati || bitis.TimeOfDay > veteriner.BitisSaati)
                return (false, $"{veteriner.AdSoyad} yalnızca {veteriner.BaslangicSaati:hh\\:mm} - {veteriner.BitisSaati:hh\\:mm} saatleri arasında çalışıyor.", null);

            var ayniGunRandevular = await _db.Randevular
                .Where(r =>
                    r.VeterinerId == veteriner.Id &&
                    r.Durum != RandevuDurumu.Reddedildi &&
                    r.RandevuTarihi.Date == baslangic.Date)
                .ToListAsync();

            var cakisan = ayniGunRandevular.FirstOrDefault(r =>
                baslangic < r.RandevuTarihi.AddMinutes(r.SureDakika) &&
                bitis > r.RandevuTarihi);

            if (cakisan is not null)
                return (false, $"Çakışma: {veteriner.AdSoyad} için {cakisan.RandevuTarihi:HH:mm} - {cakisan.RandevuTarihi.AddMinutes(cakisan.SureDakika):HH:mm} arasında başka bir randevu var.", null);

            var yeniRandevu = new Randevu
            {
                PetId = pet.Id,
                HizmetId = hizmet.Id,
                VeterinerId = veteriner.Id,
                RandevuTarihi = baslangic,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret,
                Durum = RandevuDurumu.Bekliyor
            };

            _db.Randevular.Add(yeniRandevu);
            await _db.SaveChangesAsync();

            return (true, $"Randevu 'Bekliyor' durumunda oluşturuldu. (No: {yeniRandevu.Id}, Ücret: {yeniRandevu.Ucret:N2} ₺)", yeniRandevu.Id);
        }

        // 6. Hizmet türüne göre randevu sayısı ve ciro raporu (LINQ GroupBy)
        public async Task<List<HizmetCiroDto>> HizmetCiroRaporuGetirAsync()
        {
            return await _db.Randevular
                .Include(r => r.Hizmet)
                .Where(r => r.Durum != RandevuDurumu.Reddedildi)
                .GroupBy(r => new { r.HizmetId, Ad = r.Hizmet != null ? r.Hizmet.Ad : "Diğer" })
                .Select(g => new HizmetCiroDto
                {
                    HizmetId = g.Key.HizmetId,
                    HizmetAdi = g.Key.Ad,
                    RandevuSayisi = g.Count(),
                    ToplamCiro = g.Sum(r => r.Ucret)
                })
                .OrderByDescending(x => x.ToplamCiro)
                .ToListAsync();
        }

        private async Task<PetAsiRaporDto> AsiRaporuOlusturAsync(Pet pet)
        {
            var asilar = await _db.AsiKayitlari
                .Where(a => a.PetId == pet.Id)
                .OrderByDescending(a => a.UygulamaTarihi)
                .Select(a => new AsiDto
                {
                    Id = a.Id,
                    AsiAdi = a.AsiAdi,
                    UygulamaTarihi = a.UygulamaTarihi,
                    SonrakiTarih = a.SonrakiTarih,
                    YaklasiyorMu = a.SonrakiTarih.HasValue && a.SonrakiTarih.Value >= DateTime.Today
                })
                .ToListAsync();

            return new PetAsiRaporDto
            {
                PetId = pet.Id,
                PetAdi = pet.Ad,
                Tur = pet.Tur,
                GecmisAsilar = asilar,
                YaklasanAsilar = asilar
                    .Where(a => a.YaklasiyorMu)
                    .OrderBy(a => a.SonrakiTarih)
                    .ToList()
            };
        }
    }
}