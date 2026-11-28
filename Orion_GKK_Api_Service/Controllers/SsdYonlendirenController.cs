using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdYonlendirenDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdYonlendirenRepository
{
    public class SsdYonlendirenRepository : ISsdYonlendirenRepository
    {
        private readonly Context _context;

        public SsdYonlendirenRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetSsdYonlendirenDto>> GetTopSsdYonlendirenAsync()
        {
            string query = @"SELECT TOP (1000) [yon_id], [yon_cari], [yon_kod] 
                             FROM [dbo].[SSD_YONLENDIREN]";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdYonlendirenDto>(query);
            }
        }

        public async Task CreateSsdYonlendiren(CreateSsdYonlendirenDto ssdYonlendirenDto)
        {
            string query = @"INSERT INTO SSD_YONLENDIREN 
                            (yon_cari, yon_kod) 
                            VALUES (@yon_cari, @yon_kod)";
            var parameters = new DynamicParameters();
            parameters.Add("@yon_cari", ssdYonlendirenDto.yon_cari);
            parameters.Add("@yon_kod", ssdYonlendirenDto.yon_kod);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<GetSsdYonlendirenDto> GetSsdYonlendiren(int id)
        {
            string query = "SELECT * FROM SSD_YONLENDIREN WHERE yon_id = @yon_id";
            var parameters = new DynamicParameters();
            parameters.Add("@yon_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdYonlendirenDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Yönlendiren bulunamadı.");
                }
                return result;
            }
        }

        public async Task<bool> UpdateSsdYonlendiren(UpdateSsdYonlendirenDto updateSsdYonlendirenDto)
        {
            string query = @"UPDATE SSD_YONLENDIREN SET
                            yon_cari = @yon_cari,
                            yon_kod = @yon_kod
                            WHERE yon_id = @yon_id";
            var parameters = new DynamicParameters();
            parameters.Add("@yon_id", updateSsdYonlendirenDto.yon_id);
            parameters.Add("@yon_cari", updateSsdYonlendirenDto.yon_cari);
            parameters.Add("@yon_kod", updateSsdYonlendirenDto.yon_kod);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdYonlendiren(int id)
        {
            string query = "DELETE FROM SSD_YONLENDIREN WHERE yon_id = @yon_id";
            var parameters = new DynamicParameters();
            parameters.Add("@yon_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}
