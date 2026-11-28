using Orion_GKK_Api_Service.Dtos.SsdTeshisDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdTeshisRepository
{
    public interface ISsdTeshisRepository
    {
        Task CreateSsdTeshis(CreateSsdTeshisDto ssdTeshisDto);
        Task<GetSsdTeshisDto> GetSsdTeshis(int id);
        Task<IEnumerable<GetSsdTeshisDto>> GetAllSsdTeshisAsync();
        Task<bool> DeleteSsdTeshis(int id);
        Task<bool> UpdateSsdTeshis(UpdateSsdTeshisDto updateSsdTeshisDto);
    }
}
