using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdMusteriDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdMusteriRepository
{
    public class SsdMusteriRepository : ISsdMusteriRepository
    {
        private readonly Context _context;

        public SsdMusteriRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateSsdMusteri(CreateSsdMusteriDto ssdMusteriDto)
        {
            string query = @"INSERT INTO SSD_MUSTERI 
                            (mus_isim, mus_tel, mus_il, mus_ilce, mus_adres) 
                            VALUES (@mus_isim, @mus_tel, @mus_il, @mus_ilce, @mus_adres)";
            var parameters = new DynamicParameters();
            parameters.Add("@mus_isim", ssdMusteriDto.mus_isim);
            parameters.Add("@mus_tel", ssdMusteriDto.mus_tel);
            parameters.Add("@mus_il", ssdMusteriDto.mus_il);
            parameters.Add("@mus_ilce", ssdMusteriDto.mus_ilce);
            parameters.Add("@mus_adres", ssdMusteriDto.mus_adres);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetSsdMusteriDto>> GetAllSsdMusteriAsync()
        {
            string query = "SELECT mus_id, mus_isim, mus_tel, mus_il, mus_ilce, mus_adres FROM SSD_MUSTERI";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdMusteriDto>(query);
            }
        }

        public async Task<GetSsdMusteriDto> GetSsdMusteri(int id)
        {
            string query = "SELECT mus_id, mus_isim, mus_tel, mus_il, mus_ilce, mus_adres FROM SSD_MUSTERI WHERE mus_id = @mus_id";
            var parameters = new DynamicParameters();
            parameters.Add("@mus_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdMusteriDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Müşteri bulunamadı.");
                }
                return result;
            }
        }

        public async Task<bool> UpdateSsdMusteri(UpdateSsdMusteriDto updateSsdMusteriDto)
        {
            string query = @"UPDATE SSD_MUSTERI SET 
                            mus_isim = @mus_isim,
                            mus_tel = @mus_tel,
                            mus_il = @mus_il,
                            mus_ilce = @mus_ilce,
                            mus_adres = @mus_adres
                            WHERE mus_id = @mus_id";
            var parameters = new DynamicParameters();
            parameters.Add("@mus_id", updateSsdMusteriDto.mus_id);
            parameters.Add("@mus_isim", updateSsdMusteriDto.mus_isim);
            parameters.Add("@mus_tel", updateSsdMusteriDto.mus_tel);
            parameters.Add("@mus_il", updateSsdMusteriDto.mus_il);
            parameters.Add("@mus_ilce", updateSsdMusteriDto.mus_ilce);
            parameters.Add("@mus_adres", updateSsdMusteriDto.mus_adres);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdMusteri(int id)
        {
            string query = "DELETE FROM SSD_MUSTERI WHERE mus_id = @mus_id";
            var parameters = new DynamicParameters();
            parameters.Add("@mus_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}
