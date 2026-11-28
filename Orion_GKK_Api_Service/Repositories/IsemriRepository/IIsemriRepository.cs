using Orion_GKK_Api_Service.Dtos.IsEmriDtos;

namespace Orion_GKK_Api_Service.Repositories.IsemriRepository
{
    public interface IIsemriRepository
    {
        Task CreateIsemri(CreateIsemriDto createIsemriDto);
        Task<GetIsemriDto> GetIsemri(int id);
        Task<IEnumerable<GetIsemriDto>> GetAllIsemriAsync();
        Task<bool> DeleteIsemri(int id);
        Task<bool> UpdateIsemri(CreateIsemriDto updateIsemriDto);
    }
}
