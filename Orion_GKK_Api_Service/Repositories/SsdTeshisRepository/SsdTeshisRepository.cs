using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdTeshisDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdTeshisRepository
{
    public class SsdTeshisRepository : ISsdTeshisRepository
    {
        private readonly Context _context;

        public SsdTeshisRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateSsdTeshis(CreateSsdTeshisDto ssdTeshisDto)
        {
            string query = @"INSERT INTO SSD_TESHIS 
                            (teshis_ad) 
                            VALUES (@teshis_ad)";
            var parameters = new DynamicParameters();
            parameters.Add("@teshis_ad", ssdTeshisDto.teshis_ad);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetSsdTeshisDto>> GetAllSsdTeshisAsync()
        {
            string query = "SELECT teshis_id, teshis_ad FROM SSD_TESHIS";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdTeshisDto>(query);
            }
        }

        public async Task<GetSsdTeshisDto> GetSsdTeshis(int id)
        {
            string query = "SELECT teshis_id, teshis_ad FROM SSD_TESHIS WHERE teshis_id = @teshis_id";
            var parameters = new DynamicParameters();
            parameters.Add("@teshis_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdTeshisDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Teşhis bulunamadı.");
                }
                return result;
            }
        }

        public async Task<bool> UpdateSsdTeshis(UpdateSsdTeshisDto updateSsdTeshisDto)
        {
            string query = @"UPDATE SSD_TESHIS SET 
                            teshis_ad = @teshis_ad
                            WHERE teshis_id = @teshis_id";
            var parameters = new DynamicParameters();
            parameters.Add("@teshis_id", updateSsdTeshisDto.teshis_id);
            parameters.Add("@teshis_ad", updateSsdTeshisDto.teshis_ad);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdTeshis(int id)
        {
            string query = "DELETE FROM SSD_TESHIS WHERE teshis_id = @teshis_id";
            var parameters = new DynamicParameters();
            parameters.Add("@teshis_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}
