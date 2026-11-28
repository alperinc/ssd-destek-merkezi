using Orion_GKK_Api_Service.Dtos.SsdBildirimDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdBildirimRepository
{
    public interface ISsdBildirimRepository
    {
        Task CreateSsdBildirim(CreateSsdBildirimDto ssdBildirimDto);
        Task<GetSsdBildirimDto> GetSsdBildirim(int id);
        Task<IEnumerable<GetSsdBildirimDto>> GetAllSsdBildirimAsync();
        Task<string> GetLastBilIsim();
        // Orion_GKK_Api_Service\Repositories\SsdBildirimRepository\ISsdBildirimRepository.cs

        Task<GetSsdBildirimDto> GetByBilIsim(string bil_isim);
        Task<IEnumerable<GetSsdBildirimDto>> GetByMusteriIdAsync(int musteriId);
        Task<IEnumerable<GetSsdBildirimRaporDto>> GetAllRaporAsync();
        Task<bool> DeleteSsdBildirim(int id);
        Task<bool> UpdateSsdBildirim(UpdateSsdBildirimDto updateSsdBildirimDto);

        // Sayfalama
        Task<IEnumerable<GetSsdBildirimDto>> GetBildirimByDurum(int durum);
        Task<(IEnumerable<GetSsdBildirimDto> Items, int Total)> GetBildirimByDurumPaged(int durum, int page, int pageSize, string? arama);
    }
}
