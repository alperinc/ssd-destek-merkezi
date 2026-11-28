using Orion_GKK_Api_Service.Dtos.SsdPersonelDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdPersonelRepository
{
    public interface ISsdPersonelRepository
    {
        Task<IEnumerable<GetSsdPersonelDto>> GetAllPersonelAsync();
        Task<GetSsdPersonelDto> GetPersonel(int id);
        Task CreatePersonel(CreateSsdPersonelDto personelDto);
        Task<bool> UpdatePersonel(UpdateSsdPersonelDto personelDto);
        Task<bool> DeletePersonel(int id);
    }
}
