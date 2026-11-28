using Orion_GKK_Api_Service.Dtos.SsdServisDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdServisRepository
{
    public interface ISsdServisRepository
    {
        Task CreateSsdServis(CreateSsdServisDto ssdServisDto);
        Task<GetSsdServisDto> GetSsdServis(int id);
        Task<IEnumerable<GetSsdServisDto>> GetAllSsdServisAsync();
        Task<bool> DeleteSsdServis(int id);
        Task<bool> UpdateSsdServis(UpdateSsdServisDto updateSsdServisDto);
    }
}
