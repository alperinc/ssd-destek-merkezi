using Microsoft.AspNetCore.Mvc;
using Orion_GKK_Api_Service.Dtos.OperatorKullaniciDtos;
using Orion_GKK_Api_Service.Helpers;
using Orion_GKK_Api_Service.Repositories.OperatorKullaniciRepository;

namespace Orion_GKK_Api_Service.Controllers
{
    /// <summary>
    /// Operatör (Admin/User) kullanıcılarının yönetimi. Önceden appsettings.json
    /// "AppUsers" bölümündeydi; artık SSD_OPERATOR_KULLANICI tablosunda tutulur.
    /// Şifreler PBKDF2 hash olarak yalnızca burada (API) hash'lenir.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class OperatorKullaniciController : ControllerBase
    {
        private static readonly string[] GecerliRoller = { "Admin", "User", "Izleyici" };

        private readonly IOperatorKullaniciRepository _repo;

        public OperatorKullaniciController(IOperatorKullaniciRepository repo)
        {
            _repo = repo;
        }

        /// <summary>Giriş doğrulaması. Başarılıysa kullanıcı bilgisi döner (hash dönmez).</summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login(OperatorLoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.email) || string.IsNullOrWhiteSpace(dto.sifre))
                return BadRequest("E-posta ve şifre zorunludur.");

            var (kullanici, hash) = await _repo.GetByEmail(dto.email.Trim());
            if (kullanici == null || !PasswordHasher.Verify(dto.sifre, hash))
                return Unauthorized("E-posta veya şifre hatalı.");

            return Ok(kullanici);
        }

        /// <summary>Tüm operatör kullanıcıları (hash içermez).</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repo.GetAll());
        }

        /// <summary>Yeni kullanıcı (şifre burada hash'lenir).</summary>
        [HttpPost]
        public async Task<IActionResult> Create(CreateOperatorKullaniciDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ok_email) || string.IsNullOrWhiteSpace(dto.sifre))
                return BadRequest("E-posta ve şifre zorunludur.");

            if (dto.sifre.Length < 6)
                return BadRequest("Şifre en az 6 karakter olmalıdır.");

            if (!GecerliRoller.Contains(dto.ok_rol))
                return BadRequest("Geçersiz rol. Yalnızca 'Admin', 'User' veya 'Izleyici' olabilir.");

            if (await _repo.EmailKullaniliyorMu(dto.ok_email.Trim()))
                return Conflict("Bu e-posta adresi zaten kullanılıyor.");

            var id = await _repo.Create(dto, PasswordHasher.Hash(dto.sifre));
            return Ok(new { ok_id = id });
        }

        /// <summary>Şifre sıfırlama.</summary>
        [HttpPut("sifre")]
        public async Task<IActionResult> SifreSifirla(OperatorSifreDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.yeni_sifre) || dto.yeni_sifre.Length < 6)
                return BadRequest("Yeni şifre en az 6 karakter olmalıdır.");

            var ok = await _repo.UpdateSifre(dto.ok_id, PasswordHasher.Hash(dto.yeni_sifre));
            if (!ok) return NotFound("Kullanıcı bulunamadı.");
            return Ok("Şifre güncellendi.");
        }

        /// <summary>Rol değiştirme (Admin ↔ User).</summary>
        [HttpPut("rol")]
        public async Task<IActionResult> RolDegistir(OperatorRolDto dto)
        {
            if (!GecerliRoller.Contains(dto.ok_rol))
                return BadRequest("Geçersiz rol. Yalnızca 'Admin', 'User' veya 'Izleyici' olabilir.");

            var ok = await _repo.UpdateRol(dto.ok_id, dto.ok_rol);
            if (!ok) return NotFound("Kullanıcı bulunamadı.");
            return Ok("Rol güncellendi.");
        }

        /// <summary>Aktif/pasif değiştirme.</summary>
        [HttpPut("aktif")]
        public async Task<IActionResult> AktifDegistir(OperatorAktifDto dto)
        {
            var ok = await _repo.SetAktif(dto.ok_id, dto.ok_aktif);
            if (!ok) return NotFound("Kullanıcı bulunamadı.");
            return Ok(dto.ok_aktif ? "Kullanıcı aktifleştirildi." : "Kullanıcı pasifleştirildi.");
        }
    }
}
