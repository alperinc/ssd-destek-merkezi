using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdServisDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdServisRepository
{
    public class SsdServisRepository:ISsdServisRepository
    {
        private readonly Context _context;

        public SsdServisRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateSsdServis(CreateSsdServisDto ssdServisDto)
        {
            string query = @"INSERT INTO SSD_SERVIS 
                            (servis_adi,servis_il,servis_tel, servis_bilgi, servis_statu, servis_bilgi2) 
                            VALUES (@servis_adi,@servis_il, @servis_tel, @servis_bilgi, @servis_statu, @servis_bilgi2)";
            var parameters = new DynamicParameters();
            parameters.Add("@servis_adi", ssdServisDto.servis_adi);
            parameters.Add("@servis_il", ssdServisDto.servis_il);
            parameters.Add("@servis_tel", ssdServisDto.servis_tel);
            parameters.Add("@servis_bilgi", ssdServisDto.servis_bilgi);
            parameters.Add("@servis_statu", ssdServisDto.servis_statu);
            parameters.Add("@servis_bilgi2", ssdServisDto.servis_bilgi2);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetSsdServisDto>> GetAllSsdServisAsync()
        {
            string query = "SELECT servis_id, servis_adi, servis_il, servis_tel, servis_bilgi, servis_statu, servis_bilgi2 FROM SSD_SERVIS";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdServisDto>(query);
            }
        }

        public async Task<GetSsdServisDto> GetSsdServis(int id)
        {
            string query = "SELECT servis_id, servis_adi, servis_il, servis_tel, servis_bilgi, servis_statu, servis_bilgi2 FROM SSD_SERVIS WHERE servis_id = @servis_id";
            var parameters = new DynamicParameters();
            parameters.Add("@servis_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdServisDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Servis bulunamadı.");
                }
                return result;
            }
        }

        public async Task<bool> UpdateSsdServis(UpdateSsdServisDto updateSsdServisDto)
        {
            string query = @"UPDATE SSD_SERVIS SET 
                            servis_adi = @servis_adi,
                            servis_il = @servis_il,
                            servis_tel = @servis_tel,
                            servis_bilgi = @servis_bilgi,
                            servis_statu = @servis_statu,
                            servis_bilgi2 = @servis_bilgi2
                            WHERE servis_id = @servis_id";
            var parameters = new DynamicParameters();
            parameters.Add("@servis_id", updateSsdServisDto.servis_id);
            parameters.Add("@servis_adi", updateSsdServisDto.servis_adi);
            parameters.Add("@servis_il", updateSsdServisDto.servis_il);
            parameters.Add("@servis_tel", updateSsdServisDto.servis_tel);
            parameters.Add("@servis_bilgi", updateSsdServisDto.servis_bilgi);
            parameters.Add("@servis_statu", updateSsdServisDto.servis_statu);
            parameters.Add("@servis_bilgi2", updateSsdServisDto.servis_bilgi2);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdServis(int id)
        {
            string query = "DELETE FROM SSD_SERVIS WHERE servis_id = @servis_id";
            var parameters = new DynamicParameters();
            parameters.Add("@servis_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
}
}
