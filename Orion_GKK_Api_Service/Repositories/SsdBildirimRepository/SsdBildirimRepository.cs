using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdBildirimDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdBildirimRepository
{
    public class SsdBildirimRepository : ISsdBildirimRepository
    {
        private readonly Context _context;

        public SsdBildirimRepository(Context context)
        {
            _context = context;
        }

        // Bildirim listesi için ortak SELECT + JOIN (WHERE/ORDER eklenir)
        private const string BildirimSelect = @"
        SELECT
            b.*,
            s.tip_ad AS sebep_ad,
            u.urun_ad,
            m.mus_isim AS musteri_ad,
            d.durum_ad,
            m.mus_adres,
            y.yapi_ad AS yapitip_ad,
            a.aks_durum AS aksiyon_ad,
            yo.yon_cari AS yonlendiren_ad
        FROM SSD_BILDIRIM b
        LEFT JOIN SSD_TIP s ON b.bil_sebep = s.tip_id
        LEFT JOIN SSD_URUN u ON b.bil_urun = u.urun_id
        LEFT JOIN SSD_MUSTERI m ON b.bil_musteri = m.mus_id
        LEFT JOIN SSD_DURUM d ON b.bil_durum = d.durum_id
        LEFT JOIN SSD_YAPITIP y ON b.bil_yapitip = y.yapi_id
        LEFT JOIN SSD_AKSIYON a ON b.bil_aksiyon = a.aks_id
        LEFT JOIN SSD_YONLENDIREN yo ON b.bil_yonlendiren = yo.yon_id";

        /// <summary>Belirli bir duruma ait tüm bildirimler (küçük aktif kuyruklar için: Yeni, İşlemde)</summary>
        public async Task<IEnumerable<GetSsdBildirimDto>> GetBildirimByDurum(int durum)
        {
            string query = BildirimSelect + " WHERE b.bil_durum = @durum ORDER BY b.bil_tarih DESC, b.bil_id DESC";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdBildirimDto>(query, new { durum });
            }
        }

        /// <summary>Duruma göre sayfalı + aramalı bildirim listesi (Çözülenler gibi büyüyen listeler için)</summary>
        public async Task<(IEnumerable<GetSsdBildirimDto> Items, int Total)> GetBildirimByDurumPaged(int durum, int page, int pageSize, string? arama)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 200) pageSize = 50;
            var aramaLike = string.IsNullOrWhiteSpace(arama) ? null : "%" + arama.Trim() + "%";

            const string filtre = @" WHERE b.bil_durum = @durum
                AND (@arama IS NULL OR b.bil_isim LIKE @arama OR m.mus_isim LIKE @arama OR u.urun_ad LIKE @arama)";

            string query = BildirimSelect + filtre +
                @" ORDER BY b.bil_tarih DESC, b.bil_id DESC
                   OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
                   SELECT COUNT(*)
                   FROM SSD_BILDIRIM b
                   LEFT JOIN SSD_MUSTERI m ON b.bil_musteri = m.mus_id
                   LEFT JOIN SSD_URUN u ON b.bil_urun = u.urun_id" + filtre + ";";

            var p = new { durum, arama = aramaLike, offset = (page - 1) * pageSize, pageSize };
            using (var connection = _context.CreateConnection())
            using (var multi = await connection.QueryMultipleAsync(query, p))
            {
                var items = await multi.ReadAsync<GetSsdBildirimDto>();
                var total = await multi.ReadFirstAsync<int>();
                return (items, total);
            }
        }

        public async Task<string> GetLastBilIsim()
        {
            string query = @"
        SELECT TOP 1 bil_isim
        FROM SSD_BILDIRIM
        WHERE bil_isim LIKE @bil_isim_pattern
        ORDER BY
            CAST(RIGHT(bil_isim, LEN(bil_isim) - LEN(@bil_isim_prefix)) AS INT) DESC";

            string currentYear = DateTime.Now.Year.ToString();
            string bilIsimPrefix = $"SSD-{currentYear}-";
            string bilIsimPattern = $"{bilIsimPrefix}%";

            using (var connection = _context.CreateConnection())
            {
                var lastBilIsim = await connection.QueryFirstOrDefaultAsync<string>(
                    query,
                    new { bil_isim_pattern = bilIsimPattern, bil_isim_prefix = bilIsimPrefix });
                return lastBilIsim;
            }
        }



        public async Task CreateSsdBildirim(CreateSsdBildirimDto ssdBildirimDto)
        {
            string query = @"INSERT INTO SSD_BILDIRIM 
                            (bil_sebep, bil_urun, bil_musteri, bil_isim, bil_durum, bil_yapitip, bil_aksiyon, bil_yonlendiren, bil_aciklama, bil_garanti, bil_kapamanotu, bil_adet, bil_tarih, bildirim_kaptarih, bil_akstarih) 
                            VALUES (@bil_sebep, @bil_urun, @bil_musteri, @bil_isim, @bil_durum, @bil_yapitip, @bil_aksiyon, @bil_yonlendiren, @bil_aciklama, @bil_garanti, @bil_kapamanotu, @bil_adet, @bil_tarih, @bildirim_kaptarih, @bil_akstarih)";
            var parameters = new DynamicParameters();
            parameters.Add("@bil_sebep", ssdBildirimDto.bil_sebep);
            parameters.Add("@bil_urun", ssdBildirimDto.bil_urun);
            parameters.Add("@bil_musteri", ssdBildirimDto.bil_musteri);
            parameters.Add("@bil_isim", ssdBildirimDto.bil_isim);
            parameters.Add("@bil_durum", ssdBildirimDto.bil_durum);
            parameters.Add("@bil_yapitip", ssdBildirimDto.bil_yapitip);
            parameters.Add("@bil_aksiyon", ssdBildirimDto.bil_aksiyon);
            parameters.Add("@bil_yonlendiren", ssdBildirimDto.bil_yonlendiren);
            parameters.Add("@bil_aciklama", ssdBildirimDto.bil_aciklama);
            parameters.Add("@bil_garanti", ssdBildirimDto.bil_garanti);
            parameters.Add("@bil_kapamanotu", ssdBildirimDto.bil_kapamanotu);
            parameters.Add("@bil_adet", ssdBildirimDto.bil_adet);
            parameters.Add("@bil_tarih", ssdBildirimDto.bil_tarih);
            parameters.Add("@bildirim_kaptarih", ssdBildirimDto.bildirim_kaptarih);
            parameters.Add("@bil_akstarih", ssdBildirimDto.bil_akstarih);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetSsdBildirimDto>> GetAllSsdBildirimAsync()
        {
            string query = @"
        SELECT 
            b.*, 
            s.tip_ad AS sebep_ad, 
            u.urun_ad, 
            m.mus_isim AS musteri_ad, 
            d.durum_ad,
m.mus_adres,
            y.yapi_ad AS yapitip_ad, 
            a.aks_durum AS aksiyon_ad, 
            yo.yon_cari AS yonlendiren_ad
        FROM SSD_BILDIRIM b
        LEFT JOIN SSD_TIP s ON b.bil_sebep = s.tip_id
        LEFT JOIN SSD_URUN u ON b.bil_urun = u.urun_id
        LEFT JOIN SSD_MUSTERI m ON b.bil_musteri = m.mus_id
        LEFT JOIN SSD_DURUM d ON b.bil_durum = d.durum_id
        LEFT JOIN SSD_YAPITIP y ON b.bil_yapitip = y.yapi_id
        LEFT JOIN SSD_AKSIYON a ON b.bil_aksiyon = a.aks_id
        LEFT JOIN SSD_YONLENDIREN yo ON b.bil_yonlendiren = yo.yon_id";

            using (var connection = _context.CreateConnection())
            {
                var bildirimler = await connection.QueryAsync<GetSsdBildirimDto>(query);
                return bildirimler;
            }
        }


        public async Task<GetSsdBildirimDto> GetSsdBildirim(int id)
        {
            string query = @"
        SELECT 
            b.*, 
            s.tip_ad AS sebep_ad, 
            u.urun_ad, 
            m.mus_isim AS musteri_ad, 
            d.durum_ad, 
m.mus_adres,
            y.yapi_ad AS yapitip_ad, 
            a.aks_durum AS aksiyon_ad, 
            yo.yon_cari AS yonlendiren_ad
        FROM SSD_BILDIRIM b
        LEFT JOIN SSD_TIP s ON b.bil_sebep = s.tip_id
        LEFT JOIN SSD_URUN u ON b.bil_urun = u.urun_id
        LEFT JOIN SSD_MUSTERI m ON b.bil_musteri = m.mus_id
        LEFT JOIN SSD_DURUM d ON b.bil_durum = d.durum_id
        LEFT JOIN SSD_YAPITIP y ON b.bil_yapitip = y.yapi_id
        LEFT JOIN SSD_AKSIYON a ON b.bil_aksiyon = a.aks_id
        LEFT JOIN SSD_YONLENDIREN yo ON b.bil_yonlendiren = yo.yon_id
        WHERE b.bil_id = @bil_id";
            var parameters = new DynamicParameters();
            parameters.Add("@bil_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdBildirimDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Bildirim bulunamadı.");
                }
                return result;
            }
        }

        // Orion_GKK_Api_Service\Repositories\SsdBildirimRepository\SsdBildirimRepository.cs

        public async Task<IEnumerable<GetSsdBildirimDto>> GetByMusteriIdAsync(int musteriId)
        {
            string query = @"
        SELECT
            b.*,
            s.tip_ad AS sebep_ad,
            u.urun_ad,
            m.mus_isim AS musteri_ad,
            d.durum_ad,
            m.mus_adres,
            y.yapi_ad AS yapitip_ad,
            a.aks_durum AS aksiyon_ad,
            yo.yon_cari AS yonlendiren_ad
        FROM SSD_BILDIRIM b
        LEFT JOIN SSD_TIP s ON b.bil_sebep = s.tip_id
        LEFT JOIN SSD_URUN u ON b.bil_urun = u.urun_id
        LEFT JOIN SSD_MUSTERI m ON b.bil_musteri = m.mus_id
        LEFT JOIN SSD_DURUM d ON b.bil_durum = d.durum_id
        LEFT JOIN SSD_YAPITIP y ON b.bil_yapitip = y.yapi_id
        LEFT JOIN SSD_AKSIYON a ON b.bil_aksiyon = a.aks_id
        LEFT JOIN SSD_YONLENDIREN yo ON b.bil_yonlendiren = yo.yon_id
        WHERE b.bil_musteri = @musteriId
        ORDER BY b.bil_tarih DESC";

            var parameters = new DynamicParameters();
            parameters.Add("@musteriId", musteriId);

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdBildirimDto>(query, parameters);
            }
        }

        public async Task<GetSsdBildirimDto> GetByBilIsim(string bil_isim)
        {
            string query = @"
SELECT 
    b.*, 
    s.tip_ad AS sebep_ad, 
    u.urun_ad, 
    m.mus_isim AS musteri_ad, 
    d.durum_ad, 
m.mus_adres,
    y.yapi_ad AS yapitip_ad, 
    a.aks_durum AS aksiyon_ad, 
    yo.yon_cari AS yonlendiren_ad
FROM SSD_BILDIRIM b
LEFT JOIN SSD_TIP s ON b.bil_sebep = s.tip_id
LEFT JOIN SSD_URUN u ON b.bil_urun = u.urun_id
LEFT JOIN SSD_MUSTERI m ON b.bil_musteri = m.mus_id
LEFT JOIN SSD_DURUM d ON b.bil_durum = d.durum_id
LEFT JOIN SSD_YAPITIP y ON b.bil_yapitip = y.yapi_id
LEFT JOIN SSD_AKSIYON a ON b.bil_aksiyon = a.aks_id
LEFT JOIN SSD_YONLENDIREN yo ON b.bil_yonlendiren = yo.yon_id
WHERE LOWER(b.bil_isim) = LOWER(@bil_isim)";

            var parameters = new DynamicParameters();
            parameters.Add("@bil_isim", bil_isim.Trim());


            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdBildirimDto>(query, parameters);
                return result;
            }
        }

        public async Task<bool> UpdateSsdBildirim(UpdateSsdBildirimDto updateSsdBildirimDto)
        {
            string query = @"UPDATE SSD_BILDIRIM SET 
                            bil_sebep = @bil_sebep,
                            bil_urun = @bil_urun,
                            bil_musteri = @bil_musteri,
                            bil_isim = @bil_isim,
                            bil_durum = @bil_durum,
                            bil_yapitip = @bil_yapitip,
                            bil_aksiyon = @bil_aksiyon,
                            bil_yonlendiren = @bil_yonlendiren,
                            bil_aciklama = @bil_aciklama,
                            bil_garanti = @bil_garanti,
                            bil_kapamanotu = @bil_kapamanotu,
                            bil_adet = @bil_adet,
                            bil_tarih = @bil_tarih,
                            bildirim_kaptarih = @bildirim_kaptarih,
                            bil_akstarih = @bil_akstarih,
                            bil_teshis_id = @bil_teshis_id
                            WHERE bil_id = @bil_id";
            var parameters = new DynamicParameters();
            parameters.Add("@bil_id", updateSsdBildirimDto.bil_id);
            parameters.Add("@bil_sebep", updateSsdBildirimDto.bil_sebep);
            parameters.Add("@bil_urun", updateSsdBildirimDto.bil_urun);
            parameters.Add("@bil_musteri", updateSsdBildirimDto.bil_musteri);
            parameters.Add("@bil_isim", updateSsdBildirimDto.bil_isim);
            parameters.Add("@bil_durum", updateSsdBildirimDto.bil_durum);
            parameters.Add("@bil_yapitip", updateSsdBildirimDto.bil_yapitip);
            parameters.Add("@bil_aksiyon", updateSsdBildirimDto.bil_aksiyon);
            parameters.Add("@bil_yonlendiren", updateSsdBildirimDto.bil_yonlendiren);
            parameters.Add("@bil_aciklama", updateSsdBildirimDto.bil_aciklama);
            parameters.Add("@bil_garanti", updateSsdBildirimDto.bil_garanti);
            parameters.Add("@bil_kapamanotu", updateSsdBildirimDto.bil_kapamanotu);
            parameters.Add("@bil_adet", updateSsdBildirimDto.bil_adet);
            parameters.Add("@bil_tarih", updateSsdBildirimDto.bil_tarih);
            parameters.Add("@bildirim_kaptarih", updateSsdBildirimDto.bildirim_kaptarih);
            parameters.Add("@bil_akstarih", updateSsdBildirimDto.bil_akstarih);
            parameters.Add("@bil_teshis_id", updateSsdBildirimDto.bil_teshis_id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdBildirim(int id)
        {
            string query = "DELETE FROM SSD_BILDIRIM WHERE bil_id = @bil_id";
            var parameters = new DynamicParameters();
            parameters.Add("@bil_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
        public async Task<IEnumerable<GetSsdBildirimRaporDto>> GetAllRaporAsync()
        {
            string query = @"
SELECT 
    [bildirim_id],
    [bildirim_adi],
    [bildirim_tarihi],
    [asama],
    [urun_adi],
    [urun_adi_tr],
    [sebep],
    [sebep_tr],
    [musteri_bildirimi],
    [musteri],
    [bolge],
    [urun_adet],
    [ssd_aciklamasi],
    [aksiyon_plani],
    [aksiyon_tarihi],
    [servis],
    [kargo],
    [adet],
    [yapi_tipi],
    [yapi_tipi_tr],
    [kayit_ilgilisi],
    [garanti],
    [kapama_notu],
    [kapama_tarihi],
    [teshis],
    [teshis_tr],
    [uretim_tarihi]
FROM SSD_RAPOR
";

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<GetSsdBildirimRaporDto>(query);
                return result;
            }
        }
    }
}