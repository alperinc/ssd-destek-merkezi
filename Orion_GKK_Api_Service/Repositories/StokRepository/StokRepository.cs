using Orion_GKK_Api_Service.Dtos.StokDtos;
using Orion_GKK_Api_Service.Models.DapperContext;
using Dapper;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Orion_GKK_Api_Service.Repositories.StokRepository
{
    public class StokRepository : IStokRepository
    {
        private readonly Context _context;
        public StokRepository(Context context)
        {
            _context = context;
        }

        public async Task<List<ResultStokDto>> GetAllStokAsync()
        {
            string query = "SELECT s_id, s_adi, s_kod FROM STOKLAR";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultStokDto>(query);
                return values.ToList();
            }
        }
        public async Task<List<ResultStokDto>> GetStoklarByKodAsync(string kod)
        {
            string query;
            object parameters;

            if (string.IsNullOrEmpty(kod))
            {
                // Kod parametresi yoksa tüm stokları getir
                query = "SELECT s_id, s_adi, s_kod FROM STOKLAR";
                parameters = null;
            }
            else
            {
                // Kod parametresi varsa filtre uygula
                query = "SELECT s_id, s_adi, s_kod FROM STOKLAR WHERE s_kod LIKE @kodPattern";
                parameters = new { kodPattern = kod + "%" };
            }

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultStokDto>(query, parameters);
                return values.ToList();
            }
        }





        public async Task<GetByIDStokDto> GetStok(int id)
        {
            string query = "SELECT s_adi, s_kod FROM STOKLAR WHERE s_id = @s_id";
            var parameters = new DynamicParameters();
            parameters.Add("@s_id", id);
            using (var connection = _context.CreateConnection())
            {
                var value = await connection.QueryFirstOrDefaultAsync<GetByIDStokDto>(query, parameters);
                return value;
            }
        }
    }
}


