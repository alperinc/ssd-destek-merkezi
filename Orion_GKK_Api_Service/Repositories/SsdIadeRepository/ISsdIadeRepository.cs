using Orion_GKK_Api_Service.Dtos.SsdIadeDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdIadeRepository
{
    public interface ISsdIadeRepository
    {
        Task CreateSsdIade(CreateSsdIadeDto ssdIadeDto);
        Task<GetSsdIadeDto> GetSsdIade(int id);
        Task<IEnumerable<GetSsdIadeDto>> GetAllSsdIadeAsync();
        Task<bool> DeleteSsdIade(int id);
        Task<bool> UpdateSsdIade(UpdateSsdIadeDto updateSsdIadeDto);
    }
}
