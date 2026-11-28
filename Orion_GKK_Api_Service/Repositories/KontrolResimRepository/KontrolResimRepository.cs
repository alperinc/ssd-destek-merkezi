using Orion_GKK_Api_Service.Dtos.KontrolResimDtos;
using Orion_GKK_Api_Service.Models.DapperContext;
using Dapper;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Orion_GKK_Api_Service.Repositories.KontrolResimRepository
{
    public class KontrolResimRepository : IKontrolResimRepository
    {
        private readonly Context _context;
        public KontrolResimRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateKontrolResim(CreateKontrolResimDto kontrolResimDto)
        {
            string query = "INSERT INTO KONTROL_RESIM (ko_resimyolu, ko_resimkt) VALUES (@ResimYolu, @ResimKT)";
            var parameters = new DynamicParameters();
            parameters.Add("@ResimYolu", kontrolResimDto.ResimYolu);
            parameters.Add("@ResimKT", kontrolResimDto.ResimKT);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<bool> DeleteKontrolResim(int id)
        {
            string query = "DELETE FROM KONTROL_RESIM WHERE ko_resimid = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<List<ResultKontrolResimDto>> GetAllKontrolResimAsync()
        {
            string query = "SELECT ko_resimid AS Id, ko_resimyolu AS ResimYolu, ko_resimkt AS ResimKT FROM KONTROL_RESIM";
            using (var connection = _context.CreateConnection())
            {
                var resimler = await connection.QueryAsync<ResultKontrolResimDto>(query);
                return resimler.ToList();
            }
        }

        public async Task<ResultKontrolResimDto> GetKontrolResim(int id)
        {
            string query = "SELECT ko_resimid AS Id, ko_resimyolu AS ResimYolu, ko_resimkt AS ResimKT FROM KONTROL_RESIM WHERE ko_resimid = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            using (var connection = _context.CreateConnection())
            {
                var resim = await connection.QueryFirstOrDefaultAsync<ResultKontrolResimDto>(query, parameters);
                return resim;
            }
        }
    }
}
