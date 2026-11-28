using Orion_GKK_UI.Dtos.SsdBildirimDtos;
using Orion_GKK_UI.Dtos.SsdAksiyonDtos;
using Orion_GKK_UI.Dtos.SsdTeshisDtos;

namespace Orion_GKK_UI.ViewModels
{
    public class KapamaSsdBildirimViewModel
    {
        public GetSsdBildirimDto Bildirim { get; set; } // Bildirim bilgisi
        public List<UpdateSsdAksiyonDto> AksiyonList { get; set; } // Birden fazla aksiyon için liste
        public List<GetSsdTeshisDto> TeshisList { get; set; } // Teşhis listesi
    }
}
