using Dapper;
using Orion_GKK_Api_Service.Dtos.ServisPortalDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.ServisPortalRepository
{
    public class ServisPortalRepository : IServisPortalRepository
    {
        private readonly Context _context;

        public ServisPortalRepository(Context context)
        {
            _context = context;
        }

        public async Task<(GetServisKullaniciDto? kullanici, string? hash)> GetKullaniciByEmail(string email)
        {
            string query = @"SELECT k.sk_id, k.sk_servis_id, k.sk_ad, k.sk_email, k.sk_sifre_hash,
                                    s.servis_adi
                             FROM SSD_SERVIS_KULLANICI k
                             LEFT JOIN SSD_SERVIS s ON k.sk_servis_id = s.servis_id
                             WHERE k.sk_email = @email AND k.sk_aktif = 1";
            using (var connection = _context.CreateConnection())
            {
                var row = await connection.QueryFirstOrDefaultAsync(query, new { email });
                if (row == null)
                    return (null, null);

                var kullanici = new GetServisKullaniciDto
                {
                    sk_id = row.sk_id,
                    sk_servis_id = row.sk_servis_id,
                    sk_ad = row.sk_ad,
                    sk_email = row.sk_email,
                    servis_adi = row.servis_adi ?? string.Empty
                };
                return (kullanici, (string)row.sk_sifre_hash);
            }
        }

        private const string IsSelect = @"
            SELECT a.aks_id, a.bil_id, b.bil_isim, b.bil_aciklama,
                   m.mus_isim, m.mus_tel, m.mus_il, m.mus_ilce, m.mus_adres,
                   u.urun_ad, u.urun_kod,
                   a.aks_adet, a.aks_bilgi, a.aks_durum, a.aks_tarih,
                   f.sf_id
            FROM SSD_AKSIYON a
            LEFT JOIN SSD_BILDIRIM b ON a.bil_id = b.bil_id
            LEFT JOIN SSD_MUSTERI m ON b.bil_musteri = m.mus_id
            LEFT JOIN SSD_URUN u ON ISNULL(a.aks_urun_id, b.bil_urun) = u.urun_id
            LEFT JOIN SSD_SERVIS_FORM f ON f.sf_aksiyon_id = a.aks_id";

        public async Task<IEnumerable<GetServisIsDto>> GetIslerByServis(int servisId)
        {
            string query = IsSelect + @"
                WHERE a.aks_servis_id = @servisId
                ORDER BY a.aks_tarih DESC, a.aks_id DESC";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetServisIsDto>(query, new { servisId });
            }
        }

        public async Task<GetServisIsDto?> GetIsDetay(int aksId)
        {
            string query = IsSelect + " WHERE a.aks_id = @aksId";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<GetServisIsDto>(query, new { aksId });
            }
        }

        public async Task<string?> GetLastFormNo(string prefix)
        {
            string query = @"SELECT TOP 1 sf_no FROM SSD_SERVIS_FORM
                             WHERE sf_no LIKE @pattern
                             ORDER BY sf_id DESC";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<string>(query, new { pattern = prefix + "%" });
            }
        }

        public async Task<int> CreateForm(CreateServisFormDto dto, string? tsImzaYolu, string? musteriImzaYolu, string formNo)
        {
            string query = @"INSERT INTO SSD_SERVIS_FORM
                (sf_no, sf_aksiyon_id, sf_bildirim_id, sf_servis_id, sf_kullanici_id,
                 sf_musteri_adsoyad, sf_musteri_tel, sf_musteri_adres,
                 sf_urun_model, sf_satinalma_tarih,
                 sf_musteri_sikayeti, sf_ariza_aciklamasi,
                 sf_garanti_kapsaminda, sf_hata_sebebi,
                 sf_yapilan_hizmet, sf_yapilan_km, sf_hizmet_tutari,
                 sf_sonuc_giderildi, sf_sonuc_aciklama,
                 sf_ts_imza_yolu, sf_musteri_imza_yolu)
                VALUES
                (@sf_no, @sf_aksiyon_id, @sf_bildirim_id, @sf_servis_id, @sf_kullanici_id,
                 @sf_musteri_adsoyad, @sf_musteri_tel, @sf_musteri_adres,
                 @sf_urun_model, @sf_satinalma_tarih,
                 @sf_musteri_sikayeti, @sf_ariza_aciklamasi,
                 @sf_garanti_kapsaminda, @sf_hata_sebebi,
                 @sf_yapilan_hizmet, @sf_yapilan_km, @sf_hizmet_tutari,
                 @sf_sonuc_giderildi, @sf_sonuc_aciklama,
                 @sf_ts_imza_yolu, @sf_musteri_imza_yolu);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            var p = new DynamicParameters(dto);
            p.Add("@sf_no", formNo);
            p.Add("@sf_ts_imza_yolu", tsImzaYolu);
            p.Add("@sf_musteri_imza_yolu", musteriImzaYolu);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>(query, p);
            }
        }

        public async Task<GetServisFormDto?> GetForm(int sfId)
        {
            string query = @"SELECT f.*, s.servis_adi, b.bil_isim, k.sk_ad
                             FROM SSD_SERVIS_FORM f
                             LEFT JOIN SSD_SERVIS s ON f.sf_servis_id = s.servis_id
                             LEFT JOIN SSD_BILDIRIM b ON f.sf_bildirim_id = b.bil_id
                             LEFT JOIN SSD_SERVIS_KULLANICI k ON f.sf_kullanici_id = k.sk_id
                             WHERE f.sf_id = @sfId";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<GetServisFormDto>(query, new { sfId });
            }
        }

        public async Task<IEnumerable<GetFormResimDto>> GetFormResimleri(int sfId)
        {
            string query = "SELECT fr_id, fr_form_id, fr_yol, fr_tarih FROM SSD_FORM_RESIM WHERE fr_form_id = @sfId ORDER BY fr_id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetFormResimDto>(query, new { sfId });
            }
        }

        public async Task AddFormResim(int formId, string yol)
        {
            string query = "INSERT INTO SSD_FORM_RESIM (fr_form_id, fr_yol) VALUES (@formId, @yol)";
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, new { formId, yol });
            }
        }

        public async Task<IEnumerable<GetFormTakipDto>> GetFormTakipListesi()
        {
            string query = @"SELECT f.sf_id, f.sf_no, f.sf_tarih, b.bil_isim, s.servis_adi,
                                    f.sf_musteri_adsoyad, f.sf_sonuc_giderildi, f.sf_garanti_kapsaminda,
                                    (SELECT COUNT(*) FROM SSD_FORM_RESIM r WHERE r.fr_form_id = f.sf_id) AS resim_sayisi,
                                    CAST(CASE WHEN f.sf_ucret_alindi IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS anket_dolu
                             FROM SSD_SERVIS_FORM f
                             LEFT JOIN SSD_BILDIRIM b ON f.sf_bildirim_id = b.bil_id
                             LEFT JOIN SSD_SERVIS s ON f.sf_servis_id = s.servis_id
                             ORDER BY f.sf_id DESC";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetFormTakipDto>(query);
            }
        }

        public async Task<bool> UpdateFormAnket(UpdateFormAnketDto dto)
        {
            string query = @"UPDATE SSD_SERVIS_FORM SET
                                sf_ucret_alindi = @sf_ucret_alindi,
                                sf_servis_memnun = @sf_servis_memnun,
                                sf_urun_memnun = @sf_urun_memnun,
                                sf_tavsiye_eder = @sf_tavsiye_eder
                             WHERE sf_id = @sf_id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, dto) > 0;
            }
        }

        // ---- Kullanıcı yönetimi ----

        public async Task<IEnumerable<GetServisKullaniciYonetimDto>> GetKullanicilar()
        {
            string query = @"SELECT k.sk_id, k.sk_servis_id, s.servis_adi, k.sk_ad, k.sk_email, k.sk_aktif, k.sk_olusturma
                             FROM SSD_SERVIS_KULLANICI k
                             LEFT JOIN SSD_SERVIS s ON k.sk_servis_id = s.servis_id
                             ORDER BY s.servis_adi, k.sk_ad";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetServisKullaniciYonetimDto>(query);
            }
        }

        public async Task<bool> EmailKullaniliyorMu(string email)
        {
            string query = "SELECT COUNT(*) FROM SSD_SERVIS_KULLANICI WHERE sk_email = @email";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>(query, new { email }) > 0;
            }
        }

        public async Task<int> CreateKullanici(CreateServisKullaniciDto dto, string sifreHash)
        {
            string query = @"INSERT INTO SSD_SERVIS_KULLANICI (sk_servis_id, sk_ad, sk_email, sk_sifre_hash)
                             VALUES (@sk_servis_id, @sk_ad, @sk_email, @sifreHash);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>(query, new
                {
                    dto.sk_servis_id,
                    dto.sk_ad,
                    sk_email = dto.sk_email.Trim(),
                    sifreHash
                });
            }
        }

        public async Task<bool> UpdateKullaniciSifre(int skId, string sifreHash)
        {
            string query = "UPDATE SSD_SERVIS_KULLANICI SET sk_sifre_hash = @sifreHash WHERE sk_id = @skId";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { skId, sifreHash }) > 0;
            }
        }

        public async Task<bool> SetKullaniciAktif(int skId, bool aktif)
        {
            string query = "UPDATE SSD_SERVIS_KULLANICI SET sk_aktif = @aktif WHERE sk_id = @skId";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { skId, aktif }) > 0;
            }
        }

        // ---------- Web Push abonelikleri ----------

        public async Task AddAbonelik(int kullaniciId, string endpoint, string p256dh, string auth)
        {
            // Aynı endpoint zaten varsa önce sil (kullanıcı değişmiş veya yeniden abone olmuş olabilir)
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(
                    "DELETE FROM SSD_PUSH_ABONELIK WHERE pa_endpoint = @endpoint", new { endpoint });
                await connection.ExecuteAsync(
                    @"INSERT INTO SSD_PUSH_ABONELIK (pa_kullanici_id, pa_endpoint, pa_p256dh, pa_auth)
                      VALUES (@kullaniciId, @endpoint, @p256dh, @auth)",
                    new { kullaniciId, endpoint, p256dh, auth });
            }
        }

        public async Task DeleteAbonelikByEndpoint(string endpoint)
        {
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(
                    "DELETE FROM SSD_PUSH_ABONELIK WHERE pa_endpoint = @endpoint", new { endpoint });
            }
        }

        public async Task DeleteAbonelik(int paId)
        {
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(
                    "DELETE FROM SSD_PUSH_ABONELIK WHERE pa_id = @paId", new { paId });
            }
        }

        public async Task<IEnumerable<PushAbonelikDto>> GetAboneliklerByServis(int servisId)
        {
            string query = @"SELECT p.pa_id, p.pa_endpoint, p.pa_p256dh, p.pa_auth
                             FROM SSD_PUSH_ABONELIK p
                             INNER JOIN SSD_SERVIS_KULLANICI k ON p.pa_kullanici_id = k.sk_id
                             WHERE k.sk_servis_id = @servisId AND k.sk_aktif = 1";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<PushAbonelikDto>(query, new { servisId });
            }
        }
    }
}
