using Orion_GKK_Api_Service.Dtos.KontrolTanimDtos;
using Orion_GKK_Api_Service.Models.DapperContext;
using Dapper;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_Api_Service.Repositories.KontrolTanimRepository
{
    public class KontrolTanimRepository : IKontrolTanimRepository
    {
        private readonly Context _context;

        public KontrolTanimRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateKontrolTanim(CreateKontrolTanimDto kontrolTanimDto)
        {
            string query = @"INSERT INTO KONTROL_TANIMLARI 
                    (kt_stokid, kt_tanim, kt_kabulkriteri, kt_foto1, kt_sartliesik, kt_redesik, kt_tarih, kt_statu, kt_aciklama) 
                    VALUES (@kt_stokid, @kt_tanim, @kt_kabulkriteri, @kt_foto1, @kt_sartliesik, @kt_redesik, @kt_tarih, @kt_statu, @kt_aciklama)";
            var parameters = new DynamicParameters();
            parameters.Add("@kt_stokid", kontrolTanimDto.kt_stokid);
            parameters.Add("@kt_tanim", kontrolTanimDto.kt_tanim);
            parameters.Add("@kt_kabulkriteri", kontrolTanimDto.kt_kabulkriteri);
            parameters.Add("@kt_foto1", kontrolTanimDto.kt_foto1);
            parameters.Add("@kt_sartliesik", kontrolTanimDto.kt_sartliesik);
            parameters.Add("@kt_redesik", kontrolTanimDto.kt_redesik);
            parameters.Add("@kt_tarih", kontrolTanimDto.kt_tarih);
            parameters.Add("@kt_statu", kontrolTanimDto.kt_statu);
            parameters.Add("@kt_aciklama", kontrolTanimDto.kt_aciklama);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<ResultKontrolTanimDto>> GetAllKontrolTanimAsync()
        {
            string query = "SELECT kt_id, kt_stokid, kt_tanim, kt_kabulkriteri, kt_foto1, kt_sartliesik, kt_redesik, kt_tarih, kt_statu, kt_aciklama FROM KONTROL_TANIMLARI";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<ResultKontrolTanimDto>(query);
            }
        }

        public async Task<ResultKontrolTanimDto> GetKontrolTanim(int id)
        {
            string query = "SELECT kt_id, kt_stokid, kt_tanim, kt_kabulkriteri, kt_foto1, kt_sartliesik, kt_redesik, kt_tarih, kt_statu, kt_aciklama FROM KONTROL_TANIMLARI WHERE kt_id = @kt_id";
            var parameters = new DynamicParameters();
            parameters.Add("@kt_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<ResultKontrolTanimDto>(query, parameters);
            }
        }

        public async Task<bool> DeleteKontrolTanim(int id)
        {
            string query = "DELETE FROM KONTROL_TANIMLARI WHERE kt_id = @kt_id";
            var parameters = new DynamicParameters();
            parameters.Add("@kt_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> UpdateKontrolTanim(UpdateKontrolTanimDto updateKontrolTanimDto)
        {
            string query = @"UPDATE KONTROL_TANIMLARI SET 
                    kt_stokid = @kt_stokid,
                    kt_tanim = @kt_tanim,
                    kt_kabulkriteri = @kt_kabulkriteri,
                    kt_foto1 = @kt_foto1,
                    kt_sartliesik = @kt_sartliesik,
                    kt_redesik = @kt_redesik,
                    kt_tarih = @kt_tarih,
                    kt_statu = @kt_statu,
                    kt_aciklama = @kt_aciklama
                    WHERE kt_id = @kt_id";
            var parameters = new DynamicParameters();
            parameters.Add("@kt_id", updateKontrolTanimDto.kt_id);
            parameters.Add("@kt_stokid", updateKontrolTanimDto.kt_stokid);
            parameters.Add("@kt_tanim", updateKontrolTanimDto.kt_tanim);
            parameters.Add("@kt_kabulkriteri", updateKontrolTanimDto.kt_kabulkriteri);
            parameters.Add("@kt_foto1", updateKontrolTanimDto.kt_foto1);
            parameters.Add("@kt_sartliesik", updateKontrolTanimDto.kt_sartliesik);
            parameters.Add("@kt_redesik", updateKontrolTanimDto.kt_redesik);
            parameters.Add("@kt_tarih", updateKontrolTanimDto.kt_tarih);
            parameters.Add("@kt_statu", updateKontrolTanimDto.kt_statu);
            parameters.Add("@kt_aciklama", updateKontrolTanimDto.kt_aciklama);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        // GetTasksByStockIdAsync metodunun doğru dönüş tipiyle implementasyonu
        public async Task<IEnumerable<KontrolTanimDto>> GetTasksByStockIdAsync(int stockId)
        {
            string query = "SELECT kt_id, kt_stokid, kt_tanim, kt_kabulkriteri, kt_foto1, kt_sartliesik, kt_redesik, kt_tarih, kt_statu, kt_aciklama FROM KONTROL_TANIMLARI WHERE kt_stokid = @stockId";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<KontrolTanimDto>(query, new { stockId });
            }
        }

        public async Task CopyTaskAsync(int taskId, int targetStockId)
        {
            string querySelect = "SELECT kt_id, kt_stokid, kt_tanim, kt_kabulkriteri, kt_foto1, kt_sartliesik, kt_redesik, kt_tarih, kt_statu, kt_aciklama FROM KONTROL_TANIMLARI WHERE kt_id = @taskId";
            string queryInsert = @"INSERT INTO KONTROL_TANIMLARI 
                                   (kt_stokid, kt_tanim, kt_kabulkriteri, kt_sartliesik, kt_redesik, kt_tarih, kt_statu, kt_foto1, kt_aciklama) 
                                   VALUES (@kt_stokid, @kt_tanim, @kt_kabulkriteri, @kt_sartliesik, @kt_redesik, @kt_tarih, @kt_statu, @kt_foto1, @kt_aciklama)";

            using (var connection = _context.CreateConnection())
            {
                var task = await connection.QueryFirstOrDefaultAsync<KontrolTanimDto>(querySelect, new { taskId });

                if (task != null)
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@kt_stokid", targetStockId);
                    parameters.Add("@kt_tanim", task.kt_tanim);
                    parameters.Add("@kt_kabulkriteri", task.kt_kabulkriteri);
                    parameters.Add("@kt_sartliesik", task.kt_sartliesik);
                    parameters.Add("@kt_redesik", task.kt_redesik);
                    parameters.Add("@kt_tarih", DateTime.Now);
                    parameters.Add("@kt_statu", task.kt_statu);
                    parameters.Add("@kt_foto1", task.kt_foto1);
                    parameters.Add("@kt_aciklama", task.kt_aciklama);

                    await connection.ExecuteAsync(queryInsert, parameters);
                }
            }
        }
    }
}
