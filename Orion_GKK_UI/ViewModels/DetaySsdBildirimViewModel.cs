using Orion_GKK_UI.Dtos.SsdBildirimDtos;
using Orion_GKK_UI.Dtos.SsdAksiyonDtos;
using Orion_GKK_UI.Dtos.SsdTeshisDtos;
using Orion_GKK_UI.Dtos.SsdBildirimLogDtos;
using System.Collections.Generic;

namespace Orion_GKK_UI.ViewModels
{
    public class DetaySsdBildirimViewModel
    {
        public GetSsdBildirimDto Bildirim { get; set; }
        public List<AksiyonViewModel> AksiyonList { get; set; }
        public GetSsdTeshisDto Teshis { get; set; }
        public List<GetSsdBildirimLogDto> LogList { get; set; } = new();
    }
}
