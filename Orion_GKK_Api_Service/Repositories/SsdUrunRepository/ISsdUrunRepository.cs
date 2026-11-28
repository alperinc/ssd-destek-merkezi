using Orion_GKK_Api_Service.Dtos.SsdUrunDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdUrunRepository
{
    public interface ISsdUrunRepository
    {
        Task CreateSsdUrun(CreateSsdUrunDto ssdUrunDto);
        Task<GetSsdUrunDto> GetSsdUrun(int id);
        Task<IEnumerable<GetSsdUrunDto>> GetAllSsdUrunAsync();
        Task CopyStokToUrunAsync(int stokId);

        Task<bool> DeleteSsdUrun(int id);
        Task<bool> UpdateSsdUrun(UpdateSsdUrunDto updateSsdUrunDto);
    }
}
