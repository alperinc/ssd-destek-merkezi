using Orion_GKK_Api_Service.Dtos.KontrolFormuKayitDtos;

namespace Orion_GKK_Api_Service.Repositories.KontrolFormuKayitRepository
{
    public interface IKontrolFormuKayitRepository
    {
        Task<IEnumerable<ResultKontrolFormuKayitDto>> GetAllKontrolFormuKayitAsync();
        void CreateKontrolFormuKayit(CreateKontrolFormuKayitDto createKontrolFormuKayitDto);
        void DeleteKontrolFormuKayit(int id);
        void UpdateKontrolFormuKayit(UpdateKontrolFormuKayitDto updateKontrolFormuKayitDto);
        Task<ResultKontrolFormuKayitDto> GetKontrolFormuKayit(int id);
        Task<IEnumerable<ResultKontrolFormuKayitDto>> GetKontrolFormuKayitlarByKfidAsync(int kfid);
    }
}
