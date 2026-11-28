using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.ServisPortalDtos;
using Orion_GKK_Api_Service.Helpers;
using Orion_GKK_Api_Service.Repositories.ServisPortalRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServisPortalController : ControllerBase
    {
        private readonly IServisPortalRepository _repo;
        private readonly IWebHostEnvironment _environment;

        public ServisPortalController(IServisPortalRepository repo, IWebHostEnvironment environment)
        {
            _repo = repo;
            _environment = environment;
        }

        /// <summary>Servis kullanıcısı giriş doğrulaması. Başarılıysa kullanıcı bilgisi döner (hash dönmez).</summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login(ServisLoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.email) || string.IsNullOrWhiteSpace(dto.sifre))
                return BadRequest("E-posta ve şifre zorunludur.");

            var (kullanici, hash) = await _repo.GetKullaniciByEmail(dto.email.Trim());
            if (kullanici == null || !PasswordHasher.Verify(dto.sifre, hash))
                return Unauthorized("E-posta veya şifre hatalı.");

            return Ok(kullanici);
        }

        /// <summary>Servise atanmış işler</summary>
        [HttpGet("isler/{servisId}")]
        public async Task<IActionResult> GetIsler(int servisId)
        {
            var isler = await _repo.GetIslerByServis(servisId);
            return Ok(isler);
        }

        /// <summary>Tek iş detayı (form ön doldurma)</summary>
        [HttpGet("is/{aksId}")]
        public async Task<IActionResult> GetIs(int aksId)
        {
            var detay = await _repo.GetIsDetay(aksId);
            if (detay == null) return NotFound("İş bulunamadı.");
            return Ok(detay);
        }

        /// <summary>Teknik servis hizmet formunu kaydeder; yeni sf_id döner</summary>
        [HttpPost("form")]
        public async Task<IActionResult> CreateForm(CreateServisFormDto dto)
        {
            if (dto.sf_aksiyon_id <= 0 || dto.sf_bildirim_id <= 0 || dto.sf_servis_id <= 0)
                return BadRequest("Aksiyon, bildirim ve servis bilgisi zorunludur.");

            // Aynı işe ikinci form girilmesin
            var mevcut = await _repo.GetIsDetay(dto.sf_aksiyon_id);
            if (mevcut == null) return NotFound("İş bulunamadı.");
            if (mevcut.sf_id != null) return Conflict("Bu iş için form zaten doldurulmuş.");

            // İmzaları dosyaya çevir
            string? tsImzaYolu = SaveSignature(dto.ts_imza_base64);
            string? musteriImzaYolu = SaveSignature(dto.musteri_imza_base64);

            // Form numarası: SF-YYYY-0001
            string prefix = $"SF-{DateTime.Now.Year}-";
            var sonNo = await _repo.GetLastFormNo(prefix);
            int sira = 1;
            if (!string.IsNullOrEmpty(sonNo) && int.TryParse(sonNo.Substring(prefix.Length), out int sonSira))
                sira = sonSira + 1;
            string formNo = prefix + sira.ToString("D4");

            int sfId = await _repo.CreateForm(dto, tsImzaYolu, musteriImzaYolu, formNo);
            return Ok(new { sf_id = sfId, sf_no = formNo });
        }

        /// <summary>Forma fotoğraf ekler (hatalı ürün fotoğrafları)</summary>
        [HttpPost("form/{sfId}/resim")]
        public async Task<IActionResult> AddFormResim(int sfId, [FromForm] IFormFile file)
        {
            var form = await _repo.GetForm(sfId);
            if (form == null) return NotFound("Form bulunamadı.");

            var (ok, error) = FileUploadValidator.Validate(file);
            if (!ok) return BadRequest(error);

            var fileName = FileUploadValidator.SafeFileName(file);
            var dir = Path.Combine(_environment.WebRootPath, "images", "servisform");
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relYol = Path.Combine("images", "servisform", fileName).Replace('\\', '/');
            await _repo.AddFormResim(sfId, relYol);
            return Ok(new { yol = relYol });
        }

        /// <summary>Form detayı (fotoğraflarıyla)</summary>
        [HttpGet("form/{sfId}")]
        public async Task<IActionResult> GetForm(int sfId)
        {
            var form = await _repo.GetForm(sfId);
            if (form == null) return NotFound("Form bulunamadı.");
            var resimler = await _repo.GetFormResimleri(sfId);
            return Ok(new { form, resimler });
        }

        /// <summary>Operatör dashboard takip listesi</summary>
        [HttpGet("takip")]
        public async Task<IActionResult> GetTakip()
        {
            var liste = await _repo.GetFormTakipListesi();
            return Ok(liste);
        }

        /// <summary>Üretici firma anket bölümü (operatör doldurur)</summary>
        [HttpPut("form/anket")]
        public async Task<IActionResult> UpdateAnket(UpdateFormAnketDto dto)
        {
            var updated = await _repo.UpdateFormAnket(dto);
            if (!updated) return NotFound("Form bulunamadı.");
            return Ok("Anket kaydedildi.");
        }

        // ---------- Kullanıcı yönetimi (operatör dashboard'u kullanır) ----------

        /// <summary>Tüm servis kullanıcıları</summary>
        [HttpGet("kullanicilar")]
        public async Task<IActionResult> GetKullanicilar()
        {
            return Ok(await _repo.GetKullanicilar());
        }

        /// <summary>Yeni servis kullanıcısı (şifre burada hash'lenir)</summary>
        [HttpPost("kullanici")]
        public async Task<IActionResult> CreateKullanici(CreateServisKullaniciDto dto)
        {
            if (dto.sk_servis_id <= 0 || string.IsNullOrWhiteSpace(dto.sk_ad) ||
                string.IsNullOrWhiteSpace(dto.sk_email) || string.IsNullOrWhiteSpace(dto.sifre))
                return BadRequest("Servis, ad, e-posta ve şifre zorunludur.");

            if (dto.sifre.Length < 6)
                return BadRequest("Şifre en az 6 karakter olmalıdır.");

            if (await _repo.EmailKullaniliyorMu(dto.sk_email.Trim()))
                return Conflict("Bu e-posta adresi zaten kullanılıyor.");

            var skId = await _repo.CreateKullanici(dto, PasswordHasher.Hash(dto.sifre));
            return Ok(new { sk_id = skId });
        }

        /// <summary>Şifre sıfırlama</summary>
        [HttpPut("kullanici/sifre")]
        public async Task<IActionResult> SifreSifirla(SifreSifirlaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.yeni_sifre) || dto.yeni_sifre.Length < 6)
                return BadRequest("Yeni şifre en az 6 karakter olmalıdır.");

            var ok2 = await _repo.UpdateKullaniciSifre(dto.sk_id, PasswordHasher.Hash(dto.yeni_sifre));
            if (!ok2) return NotFound("Kullanıcı bulunamadı.");
            return Ok("Şifre güncellendi.");
        }

        /// <summary>Aktif/pasif değiştirme</summary>
        [HttpPut("kullanici/aktif")]
        public async Task<IActionResult> AktifDegistir(AktifDegistirDto dto)
        {
            var ok3 = await _repo.SetKullaniciAktif(dto.sk_id, dto.sk_aktif);
            if (!ok3) return NotFound("Kullanıcı bulunamadı.");
            return Ok(dto.sk_aktif ? "Kullanıcı aktifleştirildi." : "Kullanıcı pasifleştirildi.");
        }

        // ---------- Web Push abonelikleri ----------

        /// <summary>Tarayıcı push aboneliğini kaydeder</summary>
        [HttpPost("push/abone")]
        public async Task<IActionResult> PushAbone(PushAboneDto dto)
        {
            if (dto.sk_id <= 0 || string.IsNullOrWhiteSpace(dto.endpoint) ||
                string.IsNullOrWhiteSpace(dto.p256dh) || string.IsNullOrWhiteSpace(dto.auth))
                return BadRequest("Eksik abonelik bilgisi.");

            await _repo.AddAbonelik(dto.sk_id, dto.endpoint, dto.p256dh, dto.auth);
            return Ok();
        }

        /// <summary>Push aboneliğini siler (kullanıcı bildirimleri kapattığında)</summary>
        [HttpPost("push/abone-sil")]
        public async Task<IActionResult> PushAboneSil(PushAboneSilDto dto)
        {
            if (!string.IsNullOrWhiteSpace(dto.endpoint))
                await _repo.DeleteAbonelikByEndpoint(dto.endpoint);
            return Ok();
        }

        /// <summary>Canvas imzasını (base64 PNG) doğrulayıp dosyaya kaydeder, relative yol döner</summary>
        private string? SaveSignature(string? base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
                return null;

            // "data:image/png;base64," ön ekini ayıkla
            var comma = base64.IndexOf(',');
            if (base64.StartsWith("data:") && comma > 0)
                base64 = base64.Substring(comma + 1);

            byte[] bytes;
            try { bytes = Convert.FromBase64String(base64); }
            catch (FormatException) { return null; }

            // Boyut limiti (imza için 500 KB fazlasıyla yeter) ve PNG imza kontrolü
            if (bytes.Length == 0 || bytes.Length > 500 * 1024)
                return null;
            if (bytes.Length < 8 || bytes[0] != 0x89 || bytes[1] != 0x50 || bytes[2] != 0x4E || bytes[3] != 0x47)
                return null;

            var dir = Path.Combine(_environment.WebRootPath, "images", "imza");
            Directory.CreateDirectory(dir);
            var fileName = Guid.NewGuid().ToString("N") + ".png";
            System.IO.File.WriteAllBytes(Path.Combine(dir, fileName), bytes);
            return Path.Combine("images", "imza", fileName).Replace('\\', '/');
        }
    }
}
