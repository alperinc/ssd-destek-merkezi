using Orion_GKK_Api_Service.Dtos.SsdMusteriDtos;
namespace Orion_GKK_Api_Service.Repositories.SsdMusteriRepository
{
    public interface ISsdMusteriRepository
    {
            
        Task CreateSsdMusteri(CreateSsdMusteriDto ssdMusteriDto);
        Task<GetSsdMusteriDto> GetSsdMusteri(int id);
        Task<IEnumerable<GetSsdMusteriDto>> GetAllSsdMusteriAsync();
        Task<bool> DeleteSsdMusteri(int id);
        Task<bool> UpdateSsdMusteri(UpdateSsdMusteriDto updateSsdMusteriDto);
    }
}

