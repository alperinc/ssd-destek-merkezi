using Orion_GKK_Api_Service.Dtos.SsdYonlendirenDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdYonlendirenRepository
{
    public interface ISsdYonlendirenRepository
    {
        Task<IEnumerable<GetSsdYonlendirenDto>> GetTopSsdYonlendirenAsync();
        Task CreateSsdYonlendiren(CreateSsdYonlendirenDto ssdYonlendirenDto);
        Task<GetSsdYonlendirenDto> GetSsdYonlendiren(int id);
        Task<bool> UpdateSsdYonlendiren(UpdateSsdYonlendirenDto updateSsdYonlendirenDto);
        Task<bool> DeleteSsdYonlendiren(int id);
    }
}