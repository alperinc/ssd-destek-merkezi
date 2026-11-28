// KontrolFormuKayitRepository.cs
using Orion_GKK_Api_Service.Dtos.KontrolFormuKayitDtos;
using Orion_GKK_Api_Service.Models.DapperContext;
using Dapper;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_Api_Service.Repositories.KontrolFormuKayitRepository
{
    public class KontrolFormuKayitRepository : IKontrolFormuKayitRepository
    {
        private readonly Context _context;

        public KontrolFormuKayitRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ResultKontrolFormuKayitDto>> GetAllKontrolFormuKayitAsync()
        {
            string query = "SELECT kfk_id, kfk_kfid, kfk_ktid, kfk_deger, kfk_kabuladet, kfk_redadet, kfk_sonuc FROM KONTROL_FORMU_KAYITLARI";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<ResultKontrolFormuKayitDto>(query);
            }
        }

        public void CreateKontrolFormuKayit(CreateKontrolFormuKayitDto createKontrolFormuKayitDto)
        {
            string query = @"INSERT INTO KONTROL_FORMU_KAYITLARI (kfk_kfid, kfk_ktid, kfk_deger, kfk_kabuladet, kfk_redadet, kfk_sonuc)
                             VALUES (@kfk_kfid, @kfk_ktid, @kfk_deger, @kfk_kabuladet, @kfk_redadet, @kfk_sonuc)";
            var parameters = new DynamicParameters();
            parameters.Add("@kfk_kfid", createKontrolFormuKayitDto.kfk_kfid);
            parameters.Add("@kfk_ktid", createKontrolFormuKayitDto.kfk_ktid);
            parameters.Add("@kfk_deger", createKontrolFormuKayitDto.kfk_deger);
            parameters.Add("@kfk_kabuladet", createKontrolFormuKayitDto.kfk_kabuladet);
            parameters.Add("@kfk_redadet", createKontrolFormuKayitDto.kfk_redadet);
            parameters.Add("@kfk_sonuc", createKontrolFormuKayitDto.kfk_sonuc);

            using (var connection = _context.CreateConnection())
            {
                connection.Execute(query, parameters);
            }
        }

        public void DeleteKontrolFormuKayit(int id)
        {
            string query = "DELETE FROM KONTROL_FORMU_KAYITLARI WHERE kfk_id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            using (var connection = _context.CreateConnection())
            {
                connection.Execute(query, parameters);
            }
        }

        public void UpdateKontrolFormuKayit(UpdateKontrolFormuKayitDto updateKontrolFormuKayitDto)
        {
            string query = @"UPDATE KONTROL_FORMU_KAYITLARI SET 
                        kfk_deger = @kfk_deger, 
                        kfk_kabuladet = @kfk_kabuladet, 
                        kfk_redadet = @kfk_redadet, 
                        kfk_sonuc = @kfk_sonuc 
                    WHERE kfk_id = @kfk_id";
            var parameters = new DynamicParameters();
            parameters.Add("@kfk_id", updateKontrolFormuKayitDto.kfk_id);
            parameters.Add("@kfk_deger", updateKontrolFormuKayitDto.kfk_deger);
            parameters.Add("@kfk_kabuladet", updateKontrolFormuKayitDto.kfk_kabuladet);
            parameters.Add("@kfk_redadet", updateKontrolFormuKayitDto.kfk_redadet);
            parameters.Add("@kfk_sonuc", updateKontrolFormuKayitDto.kfk_sonuc);

            using (var connection = _context.CreateConnection())
            {
                connection.Execute(query, parameters);
            }
        }


        public async Task<ResultKontrolFormuKayitDto> GetKontrolFormuKayit(int id)
        {
            string query = "SELECT kfk_id, kfk_kfid, kfk_ktid, kfk_deger, kfk_kabuladet, kfk_redadet, kfk_sonuc FROM KONTROL_FORMU_KAYITLARI WHERE kfk_id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<ResultKontrolFormuKayitDto>(query, parameters);
            }
        }

        public async Task<IEnumerable<ResultKontrolFormuKayitDto>> GetKontrolFormuKayitlarByKfidAsync(int kfid)
        {
            string query = @"
                SELECT 
                    kfk.kfk_id, kfk.kfk_kfid, kfk.kfk_ktid, kfk.kfk_deger, 
                    kfk.kfk_kabuladet, kfk.kfk_redadet, kfk.kfk_sonuc, 
                    kt.kt_tanim
                FROM 
                    KONTROL_FORMU_KAYITLARI kfk
                JOIN 
                    KONTROL_TANIMLARI kt ON kfk.kfk_ktid = kt.kt_id
                WHERE 
                    kfk.kfk_kfid = @Kfid";

            var parameters = new DynamicParameters();
            parameters.Add("@Kfid", kfid);

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<ResultKontrolFormuKayitDto>(query, parameters);
            }
        }
    }
}
