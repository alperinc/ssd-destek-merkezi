using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdPersonelDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdPersonelRepository
{
    public class SsdPersonelRepository : ISsdPersonelRepository
    {
        private readonly Context _context;

        public SsdPersonelRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetSsdPersonelDto>> GetAllPersonelAsync()
        {
            string query = "SELECT personel_id, personel_ad FROM SSD_PERSONEL";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdPersonelDto>(query);
            }
        }

        public async Task<GetSsdPersonelDto> GetPersonel(int id)
        {
            string query = "SELECT personel_id, personel_ad FROM SSD_PERSONEL WHERE personel_id = @personel_id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<GetSsdPersonelDto>(query, new { personel_id = id });
            }
        }

        public async Task CreatePersonel(CreateSsdPersonelDto personelDto)
        {
            string query = "INSERT INTO SSD_PERSONEL (personel_ad) VALUES (@personel_ad)";
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, personelDto);
            }
        }

        public async Task<bool> UpdatePersonel(UpdateSsdPersonelDto personelDto)
        {
            string query = "UPDATE SSD_PERSONEL SET personel_ad = @personel_ad WHERE personel_id = @personel_id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, personelDto) > 0;
            }
        }

        public async Task<bool> DeletePersonel(int id)
        {
            string query = "DELETE FROM SSD_PERSONEL WHERE personel_id = @personel_id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { personel_id = id }) > 0;
            }
        }
    }
}
