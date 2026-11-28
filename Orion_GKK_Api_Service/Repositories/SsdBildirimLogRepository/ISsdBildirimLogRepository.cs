using Orion_GKK_Api_Service.Dtos.SsdBildirimLogDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdBildirimLogRepository
{
    public interface ISsdBildirimLogRepository
    {
        Task CreateSsdBildirimLog(CreateSsdBildirimLogDto dto);
        Task<IEnumerable<GetSsdBildirimLogDto>> GetLogsByBilId(int bil_id);
        Task<IEnumerable<GetSsdBildirimLogDto>> GetAllLogs();
    }
}
