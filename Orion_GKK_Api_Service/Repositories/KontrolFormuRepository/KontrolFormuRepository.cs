using Orion_GKK_Api_Service.Dtos.KontrolFormuDtos;
using Orion_GKK_Api_Service.Models.DapperContext;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Repositories.KontrolFormuRepository
{
    public class KontrolFormuRepository : IKontrolFormuRepository
    {
        private readonly Context _context;

        public KontrolFormuRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateKontrolFormu(CreateKontrolFormuDto createKontrolFormuDto)
        {
            string query = @"INSERT INTO KONTROL_FORMU 
                            (kf_tarih, kf_urunkodu, kf_urunadi, kf_musteri, kf_partiadedi, kf_isemrino, kf_kontroleden, kf_statü,kf_islemsonuc, kf_islemtarihi) 
                            VALUES (@kf_tarih, @kf_urunkodu, @kf_urunadi, @kf_musteri, @kf_partiadedi, @kf_isemrino, @kf_kontroleden,@kf_islemsonuc, @kf_statü, @kf_islemtarihi)";
            var parameters = new DynamicParameters(createKontrolFormuDto);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<GetKontrolFormuDto> GetKontrolFormu(int id)
        {
            string query = @"SELECT kf.*, ise.isemri_kodu, ise.isemri_adi 
                            FROM KONTROL_FORMU kf 
                            JOIN ISEMRI ise ON kf.kf_isemrino = ise.isemri_id 
                            WHERE kf.kf_id = @kf_id";
            var parameters = new DynamicParameters();
            parameters.Add("@kf_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<GetKontrolFormuDto>(query, parameters);
            }
        }

        public async Task<IEnumerable<GetKontrolFormuDto>> GetAllKontrolFormuAsync()
        {
            string query = @"SELECT kf.*, ise.isemri_kodu, ise.isemri_adi 
                            FROM KONTROL_FORMU kf 
                            JOIN ISEMRI ise ON kf.kf_isemrino = ise.isemri_id";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetKontrolFormuDto>(query);
            }
        }

        public async Task<bool> DeleteKontrolFormu(int id)
        {
            string query = "DELETE FROM KONTROL_FORMU WHERE kf_id = @kf_id";
            var parameters = new DynamicParameters();
            parameters.Add("@kf_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> UpdateKontrolFormu(UpdateKontrolFormuDto updateKontrolFormuDto)
        {
            string query = @"UPDATE KONTROL_FORMU SET 
                            kf_tarih = @kf_tarih,
                            kf_urunkodu = @kf_urunkodu,
                            kf_urunadi = @kf_urunadi,
                            kf_musteri = @kf_musteri,
                            kf_partiadedi = @kf_partiadedi,
                            kf_isemrino = @kf_isemrino,
                            kf_kontroleden = @kf_kontroleden,
                            kf_statü = @kf_statü,
                            kf_islemsonuc = @kf_islemsonuc,

                            kf_islemtarihi = @kf_islemtarihi
                            WHERE kf_id = @kf_id";
            var parameters = new DynamicParameters(updateKontrolFormuDto);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}
