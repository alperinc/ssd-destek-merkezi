using Orion_GKK_Api_Service.Dtos.SsdTipDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdTipRepository
{
    public interface ISsdTipRepository
    {
        Task CreateSsdTip(CreateSsdTipDto ssdTipDto);
        Task<GetSsdTipDto> GetSsdTip(int id);
        Task<IEnumerable<GetSsdTipDto>> GetAllSsdTipAsync();
        Task<bool> DeleteSsdTip(int id);
        Task<bool> UpdateSsdTip(UpdateSsdTipDto updateSsdTipDto);
    }
}
