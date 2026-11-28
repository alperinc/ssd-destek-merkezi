using Orion_GKK_Api_Service.Dtos.SsdDurumDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdDurumRepository
{
    public interface ISsdDurumRepository
    {
        Task CreateSsdDurum(CreateSsdDurumDto ssdDurumDto);
        Task<GetSsdDurumDto> GetSsdDurum(int id);
        Task<IEnumerable<GetSsdDurumDto>> GetAllSsdDurumAsync();
        Task<bool> DeleteSsdDurum(int id);
        Task<bool> UpdateSsdDurum(UpdateSsdDurumDto updateSsdDurumDto);
    }
}
