namespace Orion_GKK_Api_Service.Dtos.SsdAksiyonDtos
{
    public class GetSsdAksiyonDto
    {
        public int aks_id { get; set; }
        public int bil_id { get; set; }
        public int? aks_servis_id { get; set; }
        public int? aks_personel_id { get; set; }
        public int? aks_urun_id { get; set; }
        public string? urun_ad { get; set; }
        public string? urun_kod { get; set; }
        public int aks_adet { get; set; }
        public string aks_bilgi { get; set; }
        public string aks_durum { get; set; }
        public DateTime? aks_tarih { get; set; }
        public string aks_secim { get; set; }
        public DateTime? bil_akstarih { get; set; }
        public string servis_ad { get; set; }
        public string personel_ad { get; set; }
    }
}
