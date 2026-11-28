using Orion_GKK_Api_Service.Dtos.IsEmriDtos;
using Orion_GKK_Api_Service.Models.DapperContext;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Orion_GKK_Api_Service.Repositories.IsemriRepository
{
    public class IsemriRepository : IIsemriRepository
    {
        private readonly Context _context;

        public IsemriRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateIsemri(CreateIsemriDto createIsemriDto)
        {
            string query = @"INSERT INTO ISEMRI 
                            (isemri_guid, isemri_kodu, isemri_mamul, isemri_adi, isemri_bant, isemri_tarih) 
                            VALUES (@isemri_guid, @isemri_kodu, @isemri_mamul, @isemri_adi, @isemri_bant, @isemri_tarih)";
            var parameters = new DynamicParameters(createIsemriDto);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<GetIsemriDto> GetIsemri(int id)
        {
            string query = "SELECT isemri_id, isemri_guid, isemri_kodu, isemri_mamul, isemri_adi, isemri_bant, isemri_tarih FROM ISEMRI WHERE isemri_id = @isemri_id";
            var parameters = new DynamicParameters();
            parameters.Add("@isemri_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<GetIsemriDto>(query, parameters);
            }
        }

        public async Task<IEnumerable<GetIsemriDto>> GetAllIsemriAsync()
        {
            string query = "SELECT isemri_id, isemri_guid, isemri_kodu, isemri_mamul, isemri_adi, isemri_bant, isemri_tarih FROM ISEMRI";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetIsemriDto>(query);
            }
        }

        public async Task<bool> DeleteIsemri(int id)
        {
            string query = "DELETE FROM ISEMRI WHERE isemri_id = @isemri_id";
            var parameters = new DynamicParameters();
            parameters.Add("@isemri_id", id);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }

        public async Task<bool> UpdateIsemri(CreateIsemriDto updateIsemriDto)
        {
            string query = @"UPDATE ISEMRI SET 
                            isemri_guid = @isemri_guid,
                            isemri_kodu = @isemri_kodu,
                            isemri_mamul = @isemri_mamul,
                            isemri_adi = @isemri_adi,
                            isemri_bant = @isemri_bant,
                            isemri_tarih = @isemri_tarih
                            WHERE isemri_id = @isemri_id";
            var parameters = new DynamicParameters(updateIsemriDto);

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, parameters) > 0;
            }
        }
    }
}
