namespace Orion_GKK_Api_Service.Dtos.SsdBildirimLogDtos
{
    public class GetSsdBildirimLogDto
    {
        public int log_id { get; set; }
        public int bil_id { get; set; }
        public int? log_eski_durum { get; set; }
        public int log_yeni_durum { get; set; }
        public DateTime log_tarih { get; set; }
        public int? log_personel_id { get; set; }
        public string? log_aciklama { get; set; }
        public string? personel_ad { get; set; }
        public string? bil_isim { get; set; }
    }
}
