using Orion_GKK_Api_Service.Dtos.StokHareketDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Repositories.StokHareketRepository
{
    public interface IStokHareketRepository
    {
        Task<List<ResultStokHareketDto>> GetAllStokHareketAsync();
        Task<GetByIDStokHareketDto> GetStokHareket(int id);
    }
}
