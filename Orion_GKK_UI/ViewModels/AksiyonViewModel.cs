using System;

namespace Orion_GKK_UI.ViewModels
{
    public class AksiyonViewModel
    {
        public int aks_id { get; set; }
        public string servis_ad { get; set; }
        public string? urun_ad { get; set; }
        public int aks_adet { get; set; }
        public string aks_bilgi { get; set; }
        public string aks_durum { get; set; }
        public DateTime? aks_tarih { get; set; }
        public string personel_ad { get; set; }
        public string aks_secim { get; set; }
    }
}
