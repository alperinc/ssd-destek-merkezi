using Orion_GKK_Api_Service.Dtos.KontrolResimDtos;

namespace Orion_GKK_Api_Service.Repositories.KontrolResimRepository
{
    public interface IKontrolResimRepository
    {
        Task<List<ResultKontrolResimDto>> GetAllKontrolResimAsync();
        Task CreateKontrolResim(CreateKontrolResimDto kontrolResimDto);
        Task<ResultKontrolResimDto> GetKontrolResim(int id);
        Task<bool> DeleteKontrolResim(int id);
    }
}
