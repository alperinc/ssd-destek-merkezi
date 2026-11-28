using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdBildirimLogDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdBildirimLogRepository
{
    public class SsdBildirimLogRepository : ISsdBildirimLogRepository
    {
        private readonly Context _context;

        public SsdBildirimLogRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateSsdBildirimLog(CreateSsdBildirimLogDto dto)
        {
            string query = @"
                INSERT INTO SSD_BILDIRIM_LOG
                    (bil_id, log_eski_durum, log_yeni_durum, log_tarih, log_personel_id, log_aciklama)
                VALUES
                    (@bil_id, @log_eski_durum, @log_yeni_durum, GETDATE(), @log_personel_id, @log_aciklama)";

            var parameters = new DynamicParameters();
            parameters.Add("@bil_id", dto.bil_id);
            parameters.Add("@log_eski_durum", dto.log_eski_durum);
            parameters.Add("@log_yeni_durum", dto.log_yeni_durum);
            parameters.Add("@log_personel_id", dto.log_personel_id);
            parameters.Add("@log_aciklama", dto.log_aciklama);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetSsdBildirimLogDto>> GetLogsByBilId(int bil_id)
        {
            string query = @"
                SELECT l.log_id, l.bil_id, l.log_eski_durum, l.log_yeni_durum,
                       l.log_tarih, l.log_personel_id, l.log_aciklama, p.personel_ad, b.bil_isim
                FROM SSD_BILDIRIM_LOG l
                LEFT JOIN SSD_PERSONEL p ON l.log_personel_id = p.personel_id
                LEFT JOIN SSD_BILDIRIM b ON l.bil_id = b.bil_id
                WHERE l.bil_id = @bil_id
                ORDER BY l.log_tarih ASC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdBildirimLogDto>(query, new { bil_id });
            }
        }

        public async Task<IEnumerable<GetSsdBildirimLogDto>> GetAllLogs()
        {
            string query = @"
                SELECT l.log_id, l.bil_id, l.log_eski_durum, l.log_yeni_durum,
                       l.log_tarih, l.log_personel_id, l.log_aciklama, p.personel_ad, b.bil_isim
                FROM SSD_BILDIRIM_LOG l
                LEFT JOIN SSD_PERSONEL p ON l.log_personel_id = p.personel_id
                LEFT JOIN SSD_BILDIRIM b ON l.bil_id = b.bil_id
                ORDER BY l.log_tarih DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdBildirimLogDto>(query);
            }
        }
    }
}
