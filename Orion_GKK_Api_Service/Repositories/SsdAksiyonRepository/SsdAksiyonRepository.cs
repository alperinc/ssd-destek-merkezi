using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdAksiyonDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdAksiyonRepository
{
    public class SsdAksiyonRepository : ISsdAksiyonRepository
    {
        private readonly Context _context;

        public SsdAksiyonRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetSsdAksiyonDto>> GetSsdAksiyonByBilId(int bil_id)
        {
            string query = @"
                SELECT a.aks_id, a.bil_id, a.aks_servis_id, a.aks_personel_id, a.aks_urun_id,
                       a.aks_adet, a.aks_bilgi, a.aks_durum, a.aks_tarih, a.aks_secim,
                       b.bil_akstarih, s.servis_adi AS servis_ad, p.personel_ad, u.urun_ad, u.urun_kod
                FROM SSD_AKSIYON a
                INNER JOIN SSD_BILDIRIM b ON a.bil_id = b.bil_id
                LEFT JOIN SSD_SERVIS s ON a.aks_servis_id = s.servis_id
                LEFT JOIN SSD_PERSONEL p ON a.aks_personel_id = p.personel_id
                LEFT JOIN SSD_URUN u ON a.aks_urun_id = u.urun_id
                WHERE a.bil_id = @bil_id
                ORDER BY a.aks_tarih DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdAksiyonDto>(query, new { bil_id });
            }
        }

        public async Task<IEnumerable<GetSsdAksiyonDto>> GetSsdAksiyonByBilIsim(string bil_isim)
        {
            string query = @"
                SELECT a.aks_id, a.bil_id, a.aks_servis_id, a.aks_personel_id, a.aks_urun_id,
                       a.aks_adet, a.aks_bilgi, a.aks_durum, a.aks_tarih, a.aks_secim,
                       b.bil_akstarih, s.servis_adi AS servis_ad, p.personel_ad, u.urun_ad, u.urun_kod
                FROM SSD_AKSIYON a
                INNER JOIN SSD_BILDIRIM b ON a.bil_id = b.bil_id
                LEFT JOIN SSD_SERVIS s ON a.aks_servis_id = s.servis_id
                LEFT JOIN SSD_PERSONEL p ON a.aks_personel_id = p.personel_id
                LEFT JOIN SSD_URUN u ON a.aks_urun_id = u.urun_id
                WHERE b.bil_isim = @bil_isim
                ORDER BY a.aks_tarih DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdAksiyonDto>(query, new { bil_isim });
            }
        }


        public async Task CreateSsdAksiyon(CreateSsdAksiyonDto ssdAksiyonDto)
        {
            string query = @"INSERT INTO SSD_AKSIYON
                            (bil_id, aks_servis_id, aks_personel_id, aks_urun_id, aks_adet, aks_bilgi, aks_durum, aks_tarih, aks_secim)
                            VALUES (@bil_id, @aks_servis_id, @aks_personel_id, @aks_urun_id, @aks_adet, @aks_bilgi, @aks_durum, @aks_tarih, @aks_secim)";

            var parameters = new DynamicParameters();
            parameters.Add("@bil_id", ssdAksiyonDto.bil_id);
            parameters.Add("@aks_servis_id", ssdAksiyonDto.aks_servis_id);
            parameters.Add("@aks_personel_id", ssdAksiyonDto.aks_personel_id);
            parameters.Add("@aks_urun_id", ssdAksiyonDto.aks_urun_id);
            parameters.Add("@aks_adet", ssdAksiyonDto.aks_adet);
            parameters.Add("@aks_bilgi", ssdAksiyonDto.aks_bilgi);
            parameters.Add("@aks_durum", ssdAksiyonDto.aks_durum);
            parameters.Add("@aks_tarih", ssdAksiyonDto.aks_tarih);
            parameters.Add("@aks_secim", ssdAksiyonDto.aks_secim);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetSsdAksiyonDto>> GetAllSsdAksiyonAsync()
        {
            string query = @"
                SELECT a.aks_id, a.bil_id, a.aks_servis_id, a.aks_personel_id, a.aks_urun_id,
                       a.aks_adet, a.aks_bilgi, a.aks_durum, a.aks_tarih, a.aks_secim,
                       s.servis_adi AS servis_ad, p.personel_ad, u.urun_ad, u.urun_kod
                FROM SSD_AKSIYON a
                LEFT JOIN SSD_SERVIS s ON a.aks_servis_id = s.servis_id
                LEFT JOIN SSD_PERSONEL p ON a.aks_personel_id = p.personel_id
                LEFT JOIN SSD_URUN u ON a.aks_urun_id = u.urun_id";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdAksiyonDto>(query);
            }
        }

        public async Task<List<UpdateSsdAksiyonDto>> GetSsdAksiyonByAksDurum(string aks_durum)
        {
            var query = "SELECT aks_id, bil_id, aks_servis_id, aks_personel_id, aks_urun_id, aks_adet, aks_bilgi, aks_durum, aks_tarih, aks_secim FROM SSD_AKSIYON WHERE aks_durum = @aks_durum";

            using (var connection = _context.CreateConnection())
            {
                var aksiyonlar = await connection.QueryAsync<UpdateSsdAksiyonDto>(query, new { aks_durum });
                return aksiyonlar.ToList();
            }
        }




        public async Task<GetSsdAksiyonDto> GetSsdAksiyon(int id)
        {
            string query = @"
                SELECT a.aks_id, a.bil_id, a.aks_servis_id, a.aks_personel_id, a.aks_urun_id,
                       a.aks_adet, a.aks_bilgi, a.aks_durum, a.aks_tarih, a.aks_secim,
                       s.servis_adi AS servis_ad, p.personel_ad, u.urun_ad, u.urun_kod
                FROM SSD_AKSIYON a
                LEFT JOIN SSD_SERVIS s ON a.aks_servis_id = s.servis_id
                LEFT JOIN SSD_PERSONEL p ON a.aks_personel_id = p.personel_id
                LEFT JOIN SSD_URUN u ON a.aks_urun_id = u.urun_id
                WHERE a.aks_id = @aks_id";
            var parameters = new DynamicParameters();
            parameters.Add("@aks_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdAksiyonDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Aksiyon bulunamadı.");
                }
                return result;
            }
        }

        public async Task<bool> UpdateSsdAksiyon(UpdateSsdAksiyonDto updateSsdAksiyonDto)
        {
            string query = @"UPDATE SSD_AKSIYON SET
                            bil_id = @bil_id,
                            aks_servis_id = @aks_servis_id,
                            aks_personel_id = @aks_personel_id,
                            aks_urun_id = @aks_urun_id,
                            aks_adet = @aks_adet,
                            aks_bilgi = @aks_bilgi,
                            aks_durum = @aks_durum,
                            aks_tarih = @aks_tarih,
                            aks_secim = @aks_secim
                            WHERE aks_id = @aks_id";

            var parameters = new DynamicParameters();
            parameters.Add("@aks_id", updateSsdAksiyonDto.aks_id);
            parameters.Add("@bil_id", updateSsdAksiyonDto.bil_id);
            parameters.Add("@aks_servis_id", updateSsdAksiyonDto.aks_servis_id);
            parameters.Add("@aks_personel_id", updateSsdAksiyonDto.aks_personel_id);
            parameters.Add("@aks_urun_id", updateSsdAksiyonDto.aks_urun_id);
            parameters.Add("@aks_adet", updateSsdAksiyonDto.aks_adet);
            parameters.Add("@aks_bilgi", updateSsdAksiyonDto.aks_bilgi);
            parameters.Add("@aks_durum", updateSsdAksiyonDto.aks_durum);
            parameters.Add("@aks_tarih", updateSsdAksiyonDto.aks_tarih);
            parameters.Add("@aks_secim", updateSsdAksiyonDto.aks_secim);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdAksiyon(int id)
        {
            string query = "DELETE FROM SSD_AKSIYON WHERE aks_id = @aks_id";
            var parameters = new DynamicParameters();
            parameters.Add("@aks_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}
