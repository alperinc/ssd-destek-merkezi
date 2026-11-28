using Dapper;
using Orion_GKK_Api_Service.Dtos.SsdUrunDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.SsdUrunRepository
{
    public class SsdUrunRepository : ISsdUrunRepository
    {
        private readonly Context _context;

        public SsdUrunRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateSsdUrun(CreateSsdUrunDto ssdUrunDto)
        {
            string query = @"INSERT INTO SSD_URUN 
                            (urun_ad, urun_kod) 
                            VALUES (@urun_ad, @urun_kod)";
            var parameters = new DynamicParameters();
            parameters.Add("@urun_ad", ssdUrunDto.urun_ad);
            parameters.Add("@urun_kod", ssdUrunDto.urun_kod);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
        public async Task CopyStokToUrunAsync(int stokId)
        {
            try
            {
                string stokQuery = "SELECT s_adi, s_kod FROM STOKLAR WHERE s_id = @s_id";
                using (var connection = _context.CreateConnection())
                {
                    var stok = await connection.QueryFirstOrDefaultAsync<ResultStokDto>(stokQuery, new { s_id = stokId });
                    if (stok != null)
                    {
                        string insertQuery = @"INSERT INTO SSD_URUN (urun_ad, urun_kod) VALUES (@urun_ad, @urun_kod)";
                        await connection.ExecuteAsync(insertQuery, new { urun_ad = stok.s_adi, urun_kod = stok.s_kod });
                    }
                    else
                    {
                        throw new Exception("Stok bulunamadı.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata mesajını loglayın
                Console.WriteLine($"CopyStokToUrunAsync hata: {ex.Message}");
                throw; // İstisnayı yeniden fırlatıyoruz ki üst seviyede yakalansın
            }
        }




        public async Task<IEnumerable<GetSsdUrunDto>> GetAllSsdUrunAsync()
        {
            string query = "SELECT urun_id, urun_ad, urun_kod FROM SSD_URUN";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetSsdUrunDto>(query);
            }
        }

        public async Task<GetSsdUrunDto> GetSsdUrun(int id)
        {
            string query = "SELECT urun_id, urun_ad, urun_kod FROM SSD_URUN WHERE urun_id = @urun_id";
            var parameters = new DynamicParameters();
            parameters.Add("@urun_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetSsdUrunDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Ürün bulunamadı.");
                }
                return result;
            }
        }

        public async Task<bool> UpdateSsdUrun(UpdateSsdUrunDto updateSsdUrunDto)
        {
            string query = @"UPDATE SSD_URUN SET 
                            urun_ad = @urun_ad,
                            urun_kod = @urun_kod
                            WHERE urun_id = @urun_id";
            var parameters = new DynamicParameters();
            parameters.Add("@urun_id", updateSsdUrunDto.urun_id);
            parameters.Add("@urun_ad", updateSsdUrunDto.urun_ad);
            parameters.Add("@urun_kod", updateSsdUrunDto.urun_kod);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteSsdUrun(int id)
        {
            string query = "DELETE FROM SSD_URUN WHERE urun_id = @urun_id";
            var parameters = new DynamicParameters();
            parameters.Add("@urun_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}