using Orion_GKK_Api_Service.Dtos.ServisPortalDtos;

namespace Orion_GKK_Api_Service.Repositories.ServisPortalRepository
{
    public interface IServisPortalRepository
    {
        /// <summary>E-postaya göre kullanıcı + hash döner (yalnızca login doğrulaması için, dışarı sızdırılmaz)</summary>
        Task<(GetServisKullaniciDto? kullanici, string? hash)> GetKullaniciByEmail(string email);

        /// <summary>Servise atanmış işler (aksiyonlar), form durumu ile</summary>
        Task<IEnumerable<GetServisIsDto>> GetIslerByServis(int servisId);

        /// <summary>Tek iş detayı (form ön doldurma için)</summary>
        Task<GetServisIsDto?> GetIsDetay(int aksId);

        /// <summary>Formu kaydeder, yeni sf_id döner</summary>
        Task<int> CreateForm(CreateServisFormDto dto, string? tsImzaYolu, string? musteriImzaYolu, string formNo);

        /// <summary>Yıl bazlı son form numarası (SF-2026-0007 gibi)</summary>
        Task<string?> GetLastFormNo(string prefix);

        Task<GetServisFormDto?> GetForm(int sfId);
        Task<IEnumerable<GetFormResimDto>> GetFormResimleri(int sfId);
        Task AddFormResim(int formId, string yol);

        /// <summary>Operatör dashboard takip listesi</summary>
        Task<IEnumerable<GetFormTakipDto>> GetFormTakipListesi();

        /// <summary>Üretici anket bölümünü günceller</summary>
        Task<bool> UpdateFormAnket(UpdateFormAnketDto dto);

        // ---- Kullanıcı yönetimi ----
        Task<IEnumerable<GetServisKullaniciYonetimDto>> GetKullanicilar();
        Task<bool> EmailKullaniliyorMu(string email);
        Task<int> CreateKullanici(CreateServisKullaniciDto dto, string sifreHash);
        Task<bool> UpdateKullaniciSifre(int skId, string sifreHash);
        Task<bool> SetKullaniciAktif(int skId, bool aktif);

        // Web Push abonelikleri
        Task AddAbonelik(int kullaniciId, string endpoint, string p256dh, string auth);
        Task DeleteAbonelikByEndpoint(string endpoint);
        Task DeleteAbonelik(int paId);
        Task<IEnumerable<PushAbonelikDto>> GetAboneliklerByServis(int servisId);
    }
}
