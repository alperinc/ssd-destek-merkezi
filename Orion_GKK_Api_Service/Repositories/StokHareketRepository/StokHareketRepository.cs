using Orion_GKK_Api_Service.Dtos.StokHareketDtos;
using Orion_GKK_Api_Service.Models.DapperContext;
using Dapper;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Orion_GKK_Api_Service.Repositories.StokHareketRepository
{
    public class StokHareketRepository : IStokHareketRepository
    {
        private readonly Context _context;
        public StokHareketRepository(Context context)
        {
            _context = context;
        }

        //public async Task<List<ResultStokHareketDto>> GetAllStokHareketAsync()
        //{
        //    string query = "SELECT * FROM STOK_HAREKETLERI";
        //    using (var connection = _context.CreateConnection())
        //    {
        //        var values = await connection.QueryAsync<ResultStokHareketDto>(query);
        //        return values.ToList();
        //    }
        //}
        public async Task<List<ResultStokHareketDto>> GetAllStokHareketAsync()
        {
            string query = @"
    SELECT sh.sh_id, sh.sh_stokid, sh.sh_miktar, sh.sh_tedarikci, sh.sh_tarih, s.s_adi, s.s_kod
    FROM STOK_HAREKETLERI sh
    INNER JOIN STOKLAR s ON sh.sh_stokid = s.s_id
    ORDER BY sh.sh_tarih DESC";  // Bu satırı ekledik

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultStokHareketDto>(query);
                return values.ToList();
            }
        }



        public async Task<GetByIDStokHareketDto> GetStokHareket(int id)
        {
            string query = "SELECT sh_id, sh_stokid, sh_miktar, sh_tedarikci, sh_tarih FROM STOK_HAREKETLERI WHERE sh_id = @sh_id";
            var parameters = new DynamicParameters();
            parameters.Add("@sh_id", id);
            using (var connection = _context.CreateConnection())
            {
                var value = await connection.QueryFirstOrDefaultAsync<GetByIDStokHareketDto>(query, parameters);
                return value;
            }
        }
    }
}
