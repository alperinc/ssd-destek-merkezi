using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdYapiTipDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdYapiTipRepository
{
    public class SsdYapiTipRepository : ISsdYapiTipRepository
    {
        private readonly Context _context;

        public SsdYapiTipRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateSsdYapiTip(CreateSsdYapiTipDto ssdYapiTipDto)
        {
            string query = @"INSERT INTO SSD_YAPITIP 
                            (yapi_ad) 
                            VALUES (@yapi_ad)";
            var parameters = new DynamicParameters();
            parameters.Add("@yapi_ad", ssdYapiTipDto.yapi_ad);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetSsdYapiTipDto>> GetAllSsdYapiTipAsync()
        {
            string query = "SELECT yapi_id, yapi_ad FROM SSD_YAPITIP";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdYapiTipDto>(query);
            }
        }

        public async Task<GetSsdYapiTipDto> GetSsdYapiTip(int id)
        {
            string query = "SELECT yapi_id, yapi_ad FROM SSD_YAPITIP WHERE yapi_id = @yapi_id";
            var parameters = new DynamicParameters();
            parameters.Add("@yapi_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdYapiTipDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Yapı tipi bulunamadı.");
                }
                return result;
            }
        }

        public async Task<bool> UpdateSsdYapiTip(UpdateSsdYapiTipDto updateSsdYapiTipDto)
        {
            string query = @"UPDATE SSD_YAPITIP SET 
                            yapi_ad = @yapi_ad
                            WHERE yapi_id = @yapi_id";
            var parameters = new DynamicParameters();
            parameters.Add("@yapi_id", updateSsdYapiTipDto.yapi_id);
            parameters.Add("@yapi_ad", updateSsdYapiTipDto.yapi_ad);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdYapiTip(int id)
        {
            string query = "DELETE FROM SSD_YAPITIP WHERE yapi_id = @yapi_id";
            var parameters = new DynamicParameters();
            parameters.Add("@yapi_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}