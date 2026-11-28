using Orion_GKK_UI.Dtos.SsdBildirimDtos;
using Orion_GKK_UI.Dtos.SsdAksiyonDtos;

namespace Orion_GKK_UI.ViewModels
{
    public class InceleSsdBildirimViewModel
    {
        public GetSsdBildirimDto Bildirim { get; set; }
        public CreateSsdAksiyonDto Aksiyon { get; set; }

        public List<UpdateSsdAksiyonDto> AksiyonList { get; set; } // Aksiyon listesi eklendi


    }
}
