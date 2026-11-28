using Orion_GKK_Api_Service.Dtos.StokDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Orion_GKK_Api_Service.Repositories.StokRepository
{
    public interface IStokRepository
    {
        Task<List<ResultStokDto>> GetAllStokAsync();
        Task<List<ResultStokDto>> GetStoklarByKodAsync(string kod);

        Task<GetByIDStokDto> GetStok(int id);
    }
}
