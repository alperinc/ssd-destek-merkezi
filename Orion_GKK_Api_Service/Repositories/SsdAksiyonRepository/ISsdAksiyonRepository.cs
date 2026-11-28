using Orion_GKK_Api_Service.Dtos.SsdAksiyonDtos;

namespace Orion_GKK_Api_Service.Repositories.SsdAksiyonRepository
{
    public interface ISsdAksiyonRepository
    {
        Task CreateSsdAksiyon(CreateSsdAksiyonDto ssdAksiyonDto);
        Task<GetSsdAksiyonDto> GetSsdAksiyon(int id);
        //Task<GetSsdAksiyonDto> GetSsdAksiyonByAksDurum(string aks_durum);
        Task<IEnumerable<GetSsdAksiyonDto>> GetSsdAksiyonByBilId(int bil_id);
        Task<IEnumerable<GetSsdAksiyonDto>> GetSsdAksiyonByBilIsim(string bil_isim);
        Task<IEnumerable<GetSsdAksiyonDto>> GetAllSsdAksiyonAsync();
        Task<bool> DeleteSsdAksiyon(int id);
        Task<bool> UpdateSsdAksiyon(UpdateSsdAksiyonDto updateSsdAksiyonDto);
        Task<List<UpdateSsdAksiyonDto>> GetSsdAksiyonByAksDurum(string aks_durum);

    }
}
