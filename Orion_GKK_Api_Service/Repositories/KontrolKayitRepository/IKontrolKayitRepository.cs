using System.Collections.Generic;
using System.Threading.Tasks;
using Orion_GKK_Api_Service.Dtos.KontrolKayitDtos;

namespace Orion_GKK_Api_Service.Repositories.KontrolKayitRepository
{
    public interface IKontrolKayitRepository
    {
        Task<IEnumerable<ResultKontrolKayitDto>> GetAllKontrolKayitAsync();
        void CreateKontrolKayit(CreateKontrolKayitDto createKontrolKayitDto);
        void DeleteKontrolKayit(int id);
        void UpdateKontrolKayit(UpdateKontrolKayitDto updateKontrolKayitDto);
        Task<ResultKontrolKayitDto> GetKontrolKayit(int id);
        Task<IEnumerable<ResultKontrolKayitDto>> GetKontrolKayitlarByGkkIdAsync(int gkkid); // Yeni yöntem
    }
}
