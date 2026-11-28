using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdIadeDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdIadeRepository
{
    public class SsdIadeRepository : ISsdIadeRepository
    {
        private readonly Context _context;

        public SsdIadeRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateSsdIade(CreateSsdIadeDto ssdIadeDto)
        {
            string query = @"INSERT INTO SSD_IADE 
                            (iade_servis, iade_gelen, iade_gelenadet, iade_giden, iade_gidenadet, iade_tarih, iade_bilgi) 
                            VALUES (@iade_servis, @iade_gelen, @iade_gelenadet, @iade_giden, @iade_gidenadet, @iade_tarih, @iade_bilgi)";
            var parameters = new DynamicParameters();
            parameters.Add("@iade_servis", ssdIadeDto.iade_servis);
            parameters.Add("@iade_gelen", ssdIadeDto.iade_gelen);
            parameters.Add("@iade_gelenadet", ssdIadeDto.iade_gelenadet);
            parameters.Add("@iade_giden", ssdIadeDto.iade_giden);
            parameters.Add("@iade_gidenadet", ssdIadeDto.iade_gidenadet);
            parameters.Add("@iade_tarih", ssdIadeDto.iade_tarih);
            parameters.Add("@iade_bilgi", ssdIadeDto.iade_bilgi);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetSsdIadeDto>> GetAllSsdIadeAsync()
        {
            string query = "SELECT iade_id, iade_servis, iade_gelen, iade_gelenadet, iade_giden, iade_gidenadet, iade_tarih, iade_bilgi FROM SSD_IADE";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdIadeDto>(query);
            }
        }

        public async Task<GetSsdIadeDto> GetSsdIade(int id)
        {
            string query = "SELECT iade_id, iade_servis, iade_gelen, iade_gelenadet, iade_giden, iade_gidenadet, iade_tarih, iade_bilgi FROM SSD_IADE WHERE iade_id = @iade_id";
            var parameters = new DynamicParameters();
            parameters.Add("@iade_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdIadeDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("İade bulunamadı.");
                }
                return result;
            }
        }

        public async Task<bool> UpdateSsdIade(UpdateSsdIadeDto updateSsdIadeDto)
        {
            string query = @"UPDATE SSD_IADE SET 
                            iade_servis = @iade_servis,
                            iade_gelen = @iade_gelen,
                            iade_gelenadet = @iade_gelenadet,
                            iade_giden = @iade_giden,
                            iade_gidenadet = @iade_gidenadet,
                            iade_tarih = @iade_tarih,
                            iade_bilgi = @iade_bilgi
                            WHERE iade_id = @iade_id";
            var parameters = new DynamicParameters();
            parameters.Add("@iade_id", updateSsdIadeDto.iade_id);
            parameters.Add("@iade_servis", updateSsdIadeDto.iade_servis);
            parameters.Add("@iade_gelen", updateSsdIadeDto.iade_gelen);
            parameters.Add("@iade_gelenadet", updateSsdIadeDto.iade_gelenadet);
            parameters.Add("@iade_giden", updateSsdIadeDto.iade_giden);
            parameters.Add("@iade_gidenadet", updateSsdIadeDto.iade_gidenadet);
            parameters.Add("@iade_tarih", updateSsdIadeDto.iade_tarih);
            parameters.Add("@iade_bilgi", updateSsdIadeDto.iade_bilgi);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdIade(int id)
        {
            string query = "DELETE FROM SSD_IADE WHERE iade_id = @iade_id";
            var parameters = new DynamicParameters();
            parameters.Add("@iade_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}
