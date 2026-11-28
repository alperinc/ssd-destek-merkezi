using System.Collections.Generic;
using System.Threading.Tasks;
using Orion_GKK_Api_Service.Dtos.KontrolTanimDtos;

namespace Orion_GKK_Api_Service.Repositories.KontrolTanimRepository
{
    public interface IKontrolTanimRepository
    {
        Task CreateKontrolTanim(CreateKontrolTanimDto createKontrolTanimDto);
        Task<ResultKontrolTanimDto> GetKontrolTanim(int id);
        Task<IEnumerable<ResultKontrolTanimDto>> GetAllKontrolTanimAsync();
        Task<bool> DeleteKontrolTanim(int id);
        Task<bool> UpdateKontrolTanim(UpdateKontrolTanimDto updateKontrolTanimDto);

        // Burada ResultKontrolTanimDto yerine KontrolTanimDto kullanıldığına dikkat edelim
        Task<IEnumerable<KontrolTanimDto>> GetTasksByStockIdAsync(int stockId);
        Task CopyTaskAsync(int taskId, int targetStockId);
    }
}
