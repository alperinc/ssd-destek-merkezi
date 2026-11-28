using Orion_GKK_Api_Service.Dtos.KontrolKayitDtos;
using Orion_GKK_Api_Service.Models.DapperContext;
using Dapper;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_Api_Service.Repositories.KontrolKayitRepository
{
    public class KontrolKayitRepository : IKontrolKayitRepository
    {
        private readonly Context _context;

        public KontrolKayitRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ResultKontrolKayitDto>> GetAllKontrolKayitAsync()
        {
            string query = "SELECT kk_id, kk_gkkid, kk_ktid, kk_kabuladet, kk_redadet, kk_sonuc FROM KONTROL_KAYITLARI";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<ResultKontrolKayitDto>(query);
            }
        }

        public void CreateKontrolKayit(CreateKontrolKayitDto createKontrolKayitDto)
        {
            string query = @"INSERT INTO KONTROL_KAYITLARI (kk_gkkid, kk_ktid, kk_kabuladet, kk_redadet, kk_sonuc)
                             VALUES (@kk_gkkid, @kk_ktid, @kk_kabuladet, @kk_redadet, @kk_sonuc)";
            var parameters = new DynamicParameters();
            parameters.Add("@kk_gkkid", createKontrolKayitDto.kk_gkkid);
            parameters.Add("@kk_ktid", createKontrolKayitDto.kk_ktid);
            parameters.Add("@kk_kabuladet", createKontrolKayitDto.kk_kabuladet);
            parameters.Add("@kk_redadet", createKontrolKayitDto.kk_redadet);
            parameters.Add("@kk_sonuc", createKontrolKayitDto.kk_sonuc);

            using (var connection = _context.CreateConnection())
            {
                connection.Execute(query, parameters);
            }
        }

        public void DeleteKontrolKayit(int id)
        {
            string query = "DELETE FROM KONTROL_KAYITLARI WHERE kk_id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            using (var connection = _context.CreateConnection())
            {
                connection.Execute(query, parameters);
            }
        }

        public void UpdateKontrolKayit(UpdateKontrolKayitDto updateKontrolKayitDto)
        {
            string query = @"UPDATE KONTROL_KAYITLARI SET 
                             kk_gkkid = @kk_gkkid, 
                             kk_ktid = @kk_ktid, 
                             kk_kabuladet = @kk_kabuladet, 
                             kk_redadet = @kk_redadet, 
                             kk_sonuc = @kk_sonuc 
                             WHERE kk_id = @kk_id";
            var parameters = new DynamicParameters();
            parameters.Add("@kk_id", updateKontrolKayitDto.kk_id);
            parameters.Add("@kk_gkkid", updateKontrolKayitDto.kk_gkkid);
            parameters.Add("@kk_ktid", updateKontrolKayitDto.kk_ktid);
            parameters.Add("@kk_kabuladet", updateKontrolKayitDto.kk_kabuladet);
            parameters.Add("@kk_redadet", updateKontrolKayitDto.kk_redadet);
            parameters.Add("@kk_sonuc", updateKontrolKayitDto.kk_sonuc);

            using (var connection = _context.CreateConnection())
            {
                connection.Execute(query, parameters);
            }
        }

        public async Task<ResultKontrolKayitDto> GetKontrolKayit(int id)
        {
            string query = "SELECT kk_id, kk_gkkid, kk_ktid, kk_kabuladet, kk_redadet, kk_sonuc FROM KONTROL_KAYITLARI WHERE kk_id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<ResultKontrolKayitDto>(query, parameters);
            }
        }

        public async Task<IEnumerable<ResultKontrolKayitDto>> GetKontrolKayitlarByGkkIdAsync(int gkkid)
        {
            string query = "SELECT kk.kk_id, kk.kk_gkkid, kk.kk_ktid, kk.kk_kabuladet, kk.kk_redadet, kk.kk_sonuc, \r\n               kt.kt_tanim, kt.kt_aciklama, kt.kt_kabulkriteri\r\n        FROM KONTROL_KAYITLARI kk\r\n        JOIN KONTROL_TANIMLARI kt ON kk.kk_ktid = kt.kt_id\r\n        WHERE kk.kk_gkkid = @GkkId";
            var parameters = new DynamicParameters();
            parameters.Add("@GkkId", gkkid);

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<ResultKontrolKayitDto>(query, parameters);
            }
        }

    }
}
