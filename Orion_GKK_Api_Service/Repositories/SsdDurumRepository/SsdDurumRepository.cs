using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdDurumDtos;
using Orion_GKK_Api_Service.Models.DapperContext;
using Orion_GKK_Api_Service.Repositories.SsdUrunRepository;

namespace Orion_GKK_Api_Service.Repositories.SsdDurumRepository
{
    public class SsdDurumRepository : ISsdDurumRepository
    {
        private readonly Context _context;

        public SsdDurumRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateSsdDurum(CreateSsdDurumDto ssdDurumDto)
        {
            string query = @"INSERT INTO SSD_DURUM 
                            (durum_ad) 
                            VALUES (@durum_ad)";
            var parameters = new DynamicParameters();
            parameters.Add("@durum_ad", ssdDurumDto.durum_ad);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetSsdDurumDto>> GetAllSsdDurumAsync()
        {
            string query = "SELECT durum_id, durum_ad FROM SSD_DURUM";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdDurumDto>(query);
            }
        }

        public async Task<GetSsdDurumDto> GetSsdDurum(int id)
        {
            string query = "SELECT durum_id, durum_ad FROM SSD_DURUM WHERE durum_id = @durum_id";
            var parameters = new DynamicParameters();
            parameters.Add("@durum_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdDurumDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Durum bulunamadı.");
                }
                return result;
            }
        }

        public async Task<bool> UpdateSsdDurum(UpdateSsdDurumDto updateSsdDurumDto)
        {
            string query = @"UPDATE SSD_DURUM SET 
                            durum_ad = @durum_ad
                            WHERE durum_id = @durum_id";
            var parameters = new DynamicParameters();
            parameters.Add("@durum_id", updateSsdDurumDto.durum_id);
            parameters.Add("@durum_ad", updateSsdDurumDto.durum_ad);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdDurum(int id)
        {
            string query = "DELETE FROM SSD_DURUM WHERE durum_id = @durum_id";
            var parameters = new DynamicParameters();
            parameters.Add("@durum_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}