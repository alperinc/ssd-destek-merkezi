using Dapper;
using Orion_GKK_Api_Service.Dtos.OperatorKullaniciDtos;
using Orion_GKK_Api_Service.Models.DapperContext;

namespace Orion_GKK_Api_Service.Repositories.OperatorKullaniciRepository
{
    public class OperatorKullaniciRepository : IOperatorKullaniciRepository
    {
        private readonly Context _context;

        public OperatorKullaniciRepository(Context context)
        {
            _context = context;
        }

        public async Task<(GetOperatorKullaniciDto? kullanici, string? hash)> GetByEmail(string email)
        {
            // Yalnızca aktif kullanıcı giriş yapabilir (pasifse bulunmamış gibi davranır).
            string query = @"SELECT ok_id, ok_email, ok_rol, ok_dil, ok_sifre_hash
                             FROM SSD_OPERATOR_KULLANICI
                             WHERE ok_email = @email AND ok_aktif = 1";
            using (var connection = _context.CreateConnection())
            {
                var row = await connection.QueryFirstOrDefaultAsync(query, new { email });
                if (row == null)
                    return (null, null);

                var kullanici = new GetOperatorKullaniciDto
                {
                    ok_id = (int)row.ok_id,
                    ok_email = (string)row.ok_email,
                    ok_rol = (string)row.ok_rol,
                    ok_dil = (string)row.ok_dil
                };
                return (kullanici, (string)row.ok_sifre_hash);
            }
        }

        public async Task<IEnumerable<GetOperatorKullaniciYonetimDto>> GetAll()
        {
            string query = @"SELECT ok_id, ok_email, ok_rol, ok_dil, ok_aktif, ok_olusturma
                             FROM SSD_OPERATOR_KULLANICI
                             ORDER BY ok_rol DESC, ok_email";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<GetOperatorKullaniciYonetimDto>(query);
            }
        }

        public async Task<bool> EmailKullaniliyorMu(string email)
        {
            string query = "SELECT COUNT(*) FROM SSD_OPERATOR_KULLANICI WHERE ok_email = @email";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>(query, new { email }) > 0;
            }
        }

        public async Task<int> Create(CreateOperatorKullaniciDto dto, string sifreHash)
        {
            string query = @"INSERT INTO SSD_OPERATOR_KULLANICI (ok_email, ok_sifre_hash, ok_rol, ok_dil)
                             VALUES (@ok_email, @sifreHash, @ok_rol, @ok_dil);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>(query, new
                {
                    ok_email = dto.ok_email.Trim(),
                    sifreHash,
                    ok_rol = dto.ok_rol,
                    ok_dil = dto.ok_dil
                });
            }
        }

        public async Task<bool> UpdateSifre(int id, string sifreHash)
        {
            string query = "UPDATE SSD_OPERATOR_KULLANICI SET ok_sifre_hash = @sifreHash WHERE ok_id = @id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { id, sifreHash }) > 0;
            }
        }

        public async Task<bool> UpdateRol(int id, string rol)
        {
            string query = "UPDATE SSD_OPERATOR_KULLANICI SET ok_rol = @rol WHERE ok_id = @id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { id, rol }) > 0;
            }
        }

        public async Task<bool> SetAktif(int id, bool aktif)
        {
            string query = "UPDATE SSD_OPERATOR_KULLANICI SET ok_aktif = @aktif WHERE ok_id = @id";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { id, aktif }) > 0;
            }
        }
    }
}
