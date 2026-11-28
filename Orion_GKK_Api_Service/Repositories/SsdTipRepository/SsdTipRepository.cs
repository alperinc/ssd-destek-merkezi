using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdTipDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdTipRepository
{
    public class SsdTipRepository : ISsdTipRepository
    {
        private readonly Context _context;

        public SsdTipRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateSsdTip(CreateSsdTipDto ssdTipDto)
        {
            string query = @"INSERT INTO SSD_TIP 
                            (tip_ad, tip_acik) 
                            VALUES (@tip_ad, @tip_acik)";
            var parameters = new DynamicParameters();
            parameters.Add("@tip_ad", ssdTipDto.tip_ad);
            parameters.Add("@tip_acik", ssdTipDto.tip_acik);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetSsdTipDto>> GetAllSsdTipAsync()
        {
            string query = "SELECT tip_id, tip_ad, tip_acik FROM SSD_TIP";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdTipDto>(query);
            }
        }

        public async Task<GetSsdTipDto> GetSsdTip(int id)
        {
            string query = "SELECT tip_id, tip_ad, tip_acik FROM SSD_TIP WHERE tip_id = @tip_id";
            var parameters = new DynamicParameters();
            parameters.Add("@tip_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdTipDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Tip bulunamadı.");
                }
                return result;
            }
        }

        public async Task<bool> UpdateSsdTip(UpdateSsdTipDto updateSsdTipDto)
        {
            string query = @"UPDATE SSD_TIP SET 
                            tip_ad = @tip_ad,
                            tip_acik = @tip_acik
                            WHERE tip_id = @tip_id";
            var parameters = new DynamicParameters();
            parameters.Add("@tip_id", updateSsdTipDto.tip_id);
            parameters.Add("@tip_ad", updateSsdTipDto.tip_ad);
            parameters.Add("@tip_acik", updateSsdTipDto.tip_acik);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdTip(int id)
        {
            string query = "DELETE FROM SSD_TIP WHERE tip_id = @tip_id";
            var parameters = new DynamicParameters();
            parameters.Add("@tip_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}
