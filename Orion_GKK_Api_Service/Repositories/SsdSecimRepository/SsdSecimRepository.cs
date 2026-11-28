using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdSecimDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdSecimRepository
{
    public class SsdSecimRepository : ISsdSecimRepository
    {
        private readonly Context _context;

        public SsdSecimRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetSsdSecimDto>> GetAllSecimAsync()
        {
            string query = "SELECT secim_id, secim_ad FROM SSD_SECIM";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdSecimDto>(query);
            }
        }

        public async Task<GetSsdSecimDto> GetSecim(int id)
        {
            string query = "SELECT secim_id, secim_ad FROM SSD_SECIM WHERE secim_id = @secim_id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<GetSsdSecimDto>(query, new { secim_id = id });
            }
        }

        public async Task CreateSecim(CreateSsdSecimDto secimDto)
        {
            string query = "INSERT INTO SSD_SECIM (secim_ad) VALUES (@secim_ad)";
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, secimDto);
            }
        }

        public async Task<bool> UpdateSecim(UpdateSsdSecimDto secimDto)
        {
            string query = "UPDATE SSD_SECIM SET secim_ad = @secim_ad WHERE secim_id = @secim_id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, secimDto) > 0;
            }
        }

        public async Task<bool> DeleteSecim(int id)
        {
            string query = "DELETE FROM SSD_SECIM WHERE secim_id = @secim_id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { secim_id = id }) > 0;
            }
        }
    }
}
