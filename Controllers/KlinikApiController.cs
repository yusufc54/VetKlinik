using Microsoft.AspNetCore.Mvc;
using VetKlinik.Services;

namespace VetKlinik.Controllers
{
    [ApiController]
    [Route("api/klinik")]
    public class KlinikApiController : ControllerBase
    {
        private readonly KlinikServisi _servis;

        public KlinikApiController(KlinikServisi servis)
        {
            _servis = servis;
        }

        // GET: /api/klinik/veterinerler
        [HttpGet("veterinerler")]
        public async Task<IActionResult> VeterinerleriGetir()
        {
            var liste = await _servis.TumVeterinerleriGetirAsync();
            return Ok(liste); // 200 OK
        }

        // GET: /api/klinik/uygun-hekimler?hizmetId=1&tarih=2026-12-20
        [HttpGet("uygun-hekimler")]
        public async Task<IActionResult> UygunHekimleriGetir([FromQuery] int hizmetId, [FromQuery] DateTime? tarih)
        {
            if (hizmetId <= 0 || !tarih.HasValue)
                return BadRequest(new { hata = "Geçerli bir hizmetId ve tarih parametresi göndermelisiniz." }); // 400 Bad Request

            var sonuc = await _servis.UygunHekimleriGetirAsync(hizmetId, tarih.Value);
            if (sonuc is null)
                return NotFound(new { hata = "Seçilen hizmet bulunamadı." }); // 404 Not Found

            return Ok(sonuc); // 200 OK
        }

        // GET: /api/klinik/pet/1/asilar
        [HttpGet("pet/{petId:int}/asilar")]
        public async Task<IActionResult> PetAsilariniGetir(int petId)
        {
            if (petId <= 0)
                return BadRequest(new { hata = "Geçerli bir petId giriniz." }); // 400

            var rapor = await _servis.PetAsiTakvimiGetirAsync(petId);
            if (rapor is null)
                return NotFound(new { hata = "Evcil hayvan bulunamadı." }); // 404

            return Ok(rapor); // 200
        }

        // GET: /api/klinik/rapor/ciro
        [HttpGet("rapor/ciro")]
        public async Task<IActionResult> CiroRaporuGetir()
        {
            var rapor = await _servis.HizmetCiroRaporuGetirAsync();
            return Ok(rapor); // 200
        }
    }
}