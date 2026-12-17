using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using VetKlinik.Services;

namespace VetKlinik.Mcp
{
    [McpServerToolType]
    public class KlinikMcpAraclari
    {
        private readonly KlinikServisi _servis;

        public KlinikMcpAraclari(KlinikServisi servis)
        {
            _servis = servis;
        }

        [McpServerTool(Name = "uygun_saatler")]
        [Description("Belirli bir tarihte, seçilen hizmet için uygun veteriner hekimleri ve boş saatleri listeler.")]
        public async Task<string> UygunSaatler(
            [Description("Hizmet ID (örn: 1)")] int hizmetId,
            [Description("Tarih (yyyy-AA-gg formatında, örn: 2026-12-20)")] string tarih)
        {
            if (!DateTime.TryParse(tarih, out var parsedTarih))
                return "Geçersiz tarih formatı. Lütfen yyyy-AA-gg formatında girin.";

            var sonuc = await _servis.UygunHekimleriGetirAsync(hizmetId, parsedTarih);
            if (sonuc is null)
                return $"ID={hizmetId} olan hizmet bulunamadı.";

            if (sonuc.Count == 0)
                return $"{parsedTarih:dd.MM.yyyy} tarihinde uygun boş saat bulunamadı.";

            return JsonSerializer.Serialize(sonuc, new JsonSerializerOptions { WriteIndented = true });
        }

        [McpServerTool(Name = "asi_takvimi")]
        [Description("Verilen evcil hayvanın geçmiş ve yaklaşan aşı kayıtlarını döndürür.")]
        public async Task<string> AsiTakvimi(
            [Description("Evcil hayvanın adı (örn: Pamuk)")] string hayvanAdi)
        {
            var rapor = await _servis.AsiTakvimiAdaGoreGetirAsync(hayvanAdi);
            if (rapor is null)
                return $"'{hayvanAdi}' isimli evcil hayvan bulunamadı.";

            return JsonSerializer.Serialize(rapor, new JsonSerializerOptions { WriteIndented = true });
        }

        [McpServerTool(Name = "randevu_olustur")]
        [Description("Seçilen evcil hayvan, hizmet, veteriner ve tarih/saat için 'Bekliyor' durumunda randevu oluşturur. Çakışma veya mesai dışı durumlarda nedenini açıklar.")]
        public async Task<string> RandevuOlustur(
            [Description("Evcil hayvan ID")] int petId,
            [Description("Hizmet ID")] int hizmetId,
            [Description("Veteriner hekim ID")] int veterinerId,
            [Description("Randevu tarih ve saati (örn: 2026-12-20T10:30)")] string tarihSaat)
        {
            if (!DateTime.TryParse(tarihSaat, out var parsedTarih))
                return "Geçersiz tarih/saat formatı. Örnek: 2026-12-20T10:30";

            var (_, mesaj, _) = await _servis.RandevuOlusturAsync(petId, hizmetId, veterinerId, parsedTarih);
            return mesaj;
        }
    }
}