using Orion_GKK_Api_Service.Dtos.GkkKayitDtos;

public interface IGkkKayitRepository
{
    Task CreateGkkKayit(CreateGkkKayitDto createGkkKayitDto);
    Task<GetGkkKayitDto> GetGkkKayit(int id);
    Task<IEnumerable<GetGkkKayitDto>> GetAllGkkKayitAsync();
    Task<bool> DeleteGkkKayit(int id);
    Task<bool> UpdateGkkKayit(UpdateGkkKayitDto updateGkkKayitDto);
}
