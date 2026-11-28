using Orion_GKK_Api_Service.Dtos.SsdYapiTipDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdYapiTipRepository
{
    public interface ISsdYapiTipRepository
    {
        Task CreateSsdYapiTip(CreateSsdYapiTipDto ssdYapiTipDto);
        Task<GetSsdYapiTipDto> GetSsdYapiTip(int id);
        Task<IEnumerable<GetSsdYapiTipDto>> GetAllSsdYapiTipAsync();
        Task<bool> DeleteSsdYapiTip(int id);
        Task<bool> UpdateSsdYapiTip(UpdateSsdYapiTipDto updateSsdYapiTipDto);
    }
}
