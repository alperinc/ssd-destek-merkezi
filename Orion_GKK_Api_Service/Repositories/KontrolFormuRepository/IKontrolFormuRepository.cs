using Orion_GKK_Api_Service.Dtos.KontrolFormuDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Repositories.KontrolFormuRepository
{
    public interface IKontrolFormuRepository
    {
        Task CreateKontrolFormu(CreateKontrolFormuDto createKontrolFormuDto);
        Task<GetKontrolFormuDto> GetKontrolFormu(int id);
        Task<IEnumerable<GetKontrolFormuDto>> GetAllKontrolFormuAsync();
        Task<bool> DeleteKontrolFormu(int id);
        Task<bool> UpdateKontrolFormu(UpdateKontrolFormuDto updateKontrolFormuDto);
    }
}
