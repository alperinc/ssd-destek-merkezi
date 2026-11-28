using Orion_GKK_Api_Service.Dtos.GkkKayitDtos;
using Orion_GKK_Api_Service.Models.DapperContext;
using Dapper;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Orion_GKK_Api_Service.Repositories.GkkKayitRepository
{
    public class GkkKayitRepository : IGkkKayitRepository
    {
        private readonly Context _context;

        public GkkKayitRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateGkkKayit(CreateGkkKayitDto gkkKayitDto)
        {
            string query = @"INSERT INTO GKK_KAYIT 
                            (gkk_stokhareketid, gkk_orneklesemsayisi, gkk_stokhareketmiktar, gkk_kontroltarihi, gkk_sonuc, gkk_kontroleden, gkk_statu, gkk_islemtarihi) 
                            VALUES (@gkk_stokhareketid, @gkk_orneklesemsayisi, @gkk_stokhareketmiktar, @gkk_kontroltarihi, @gkk_sonuc, @gkk_kontroleden, @gkk_statu, @gkk_islemtarihi)";
            var parameters = new DynamicParameters();
            parameters.Add("@gkk_stokhareketid", gkkKayitDto.gkk_stokhareketid);
            parameters.Add("@gkk_orneklesemsayisi", gkkKayitDto.gkk_orneklesemsayisi);
            parameters.Add("@gkk_stokhareketmiktar", gkkKayitDto.gkk_stokhareketmiktar);
            parameters.Add("@gkk_kontroltarihi", gkkKayitDto.gkk_kontroltarihi);
            parameters.Add("@gkk_sonuc", gkkKayitDto.gkk_sonuc);
            parameters.Add("@gkk_kontroleden", gkkKayitDto.gkk_kontroleden);
            parameters.Add("@gkk_statu", gkkKayitDto.gkk_statu);
            parameters.Add("@gkk_islemtarihi", gkkKayitDto.gkk_islemtarihi);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<GetGkkKayitDto>> GetAllGkkKayitAsync()
        {
            string query = " SELECT gkk.gkk_id, gkk.gkk_stokhareketid, gkk.gkk_orneklesemsayisi, gkk.gkk_stokhareketmiktar, \r\n               gkk.gkk_kontroltarihi, gkk.gkk_sonuc, gkk.gkk_kontroleden, gkk.gkk_statu, gkk.gkk_islemtarihi,\r\n               sh.sh_adi\r\n        FROM GKK_KAYIT gkk\r\n        JOIN STOK_HAREKETLERI sh ON gkk.gkk_stokhareketid = sh.sh_id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetGkkKayitDto>(query);
            }
        }

        public async Task<GetGkkKayitDto> GetGkkKayit(int id)
        {
            string query = "SELECT gkk_id, gkk_stokhareketid, gkk_orneklesemsayisi, gkk_stokhareketmiktar, gkk_kontroltarihi, gkk_sonuc, gkk_kontroleden, gkk_statu, gkk_islemtarihi FROM GKK_KAYIT WHERE gkk_id = @gkk_id";
            var parameters = new DynamicParameters();
            parameters.Add("@gkk_id", id);

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryFirstOrDefaultAsync<GetGkkKayitDto>(query, parameters);
                if (result == null)
                {
                    throw new NullReferenceException("Gkk Kaydı bulunamadı.");
                }
                return result;
            }
        }


        public async Task<bool> UpdateGkkKayit(UpdateGkkKayitDto updateGkkKayitDto)
        {
            string query = @"UPDATE GKK_KAYIT SET 
                        gkk_stokhareketid = @gkk_stokhareketid,
                        gkk_orneklesemsayisi = @gkk_orneklesemsayisi,
                        gkk_stokhareketmiktar = @gkk_stokhareketmiktar,
                        gkk_kontroltarihi = @gkk_kontroltarihi,
                        gkk_sonuc = @gkk_sonuc,
                        gkk_kontroleden = @gkk_kontroleden,
                        gkk_statu = @gkk_statu,
                        gkk_islemtarihi = @gkk_islemtarihi
                        WHERE gkk_id = @gkk_id";
            var parameters = new DynamicParameters();
            parameters.Add("@gkk_id", updateGkkKayitDto.gkk_id);
            parameters.Add("@gkk_stokhareketid", updateGkkKayitDto.gkk_stokhareketid);
            parameters.Add("@gkk_orneklesemsayisi", updateGkkKayitDto.gkk_orneklesemsayisi);
            parameters.Add("@gkk_stokhareketmiktar", updateGkkKayitDto.gkk_stokhareketmiktar);
            parameters.Add("@gkk_kontroltarihi", updateGkkKayitDto.gkk_kontroltarihi);
            parameters.Add("@gkk_sonuc", updateGkkKayitDto.gkk_sonuc);
            parameters.Add("@gkk_kontroleden", updateGkkKayitDto.gkk_kontroleden);
            parameters.Add("@gkk_statu", updateGkkKayitDto.gkk_statu);
            parameters.Add("@gkk_islemtarihi", updateGkkKayitDto.gkk_islemtarihi);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> DeleteGkkKayit(int id)
        {
            string query = "DELETE FROM GKK_KAYIT WHERE gkk_id = @gkk_id";
            var parameters = new DynamicParameters();
            parameters.Add("@gkk_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}
