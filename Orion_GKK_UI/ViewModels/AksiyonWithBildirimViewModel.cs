using Orion_GKK_UI.Dtos.SsdAksiyonDtos;

namespace Orion_GKK_UI.ViewModels
{
    public class AksiyonWithBildirimViewModel
    {
        public GetSsdAksiyonDto Aksiyon { get; set; } // Aksiyon bilgileri DTO
        public int BilId { get; set; } // Bildirim ID
        public int BilDurum { get; set; } // Bildirim durumu
        public DateTime? BilAksTarih { get; set; } // Bildirim aksiyon tarihi
        public string KargoIsim { get; set; } // Kargo ismi

        // Yeni eklenen alanlar
        public DateTime? aks_tarih { get; set; } // Aksiyon tarihi
        public string personel_ad { get; set; }
        public string BilIsim { get; set; }
        public string aks_secim { get; set; } // Aksiyon tipi (Servis/Kargo)
        public string AksiyonServisAd { get; set; } // Servis adı
        // Türetme özelliği
        public string AksiyonTipi => aks_secim == "1" ? "Servis" : "Kargo"; // aks_secim'e göre aksiyon tipi
    }
}
