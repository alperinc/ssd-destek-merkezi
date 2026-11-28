using Orion_GKK_Api_Service.Dtos.OperatorKullaniciDtos;

namespace Orion_GKK_Api_Service.Repositories.OperatorKullaniciRepository
{
    public interface IOperatorKullaniciRepository
    {
        /// <summary>E-postaya göre AKTİF kullanıcı + hash döner (yalnızca login doğrulaması için).</summary>
        Task<(GetOperatorKullaniciDto? kullanici, string? hash)> GetByEmail(string email);

        Task<IEnumerable<GetOperatorKullaniciYonetimDto>> GetAll();
        Task<bool> EmailKullaniliyorMu(string email);
        Task<int> Create(CreateOperatorKullaniciDto dto, string sifreHash);
        Task<bool> UpdateSifre(int id, string sifreHash);
        Task<bool> UpdateRol(int id, string rol);
        Task<bool> SetAktif(int id, bool aktif);
    }
}
