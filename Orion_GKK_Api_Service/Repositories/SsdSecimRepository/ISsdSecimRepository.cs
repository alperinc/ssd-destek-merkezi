using Orion_GKK_Api_Service.Dtos.SsdSecimDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdSecimRepository
{
    public interface ISsdSecimRepository
    {
        Task<IEnumerable<GetSsdSecimDto>> GetAllSecimAsync();
        Task<GetSsdSecimDto> GetSecim(int id);
        Task CreateSecim(CreateSsdSecimDto secimDto);
        Task<bool> UpdateSecim(UpdateSsdSecimDto secimDto);
        Task<bool> DeleteSecim(int id);
    }
}
