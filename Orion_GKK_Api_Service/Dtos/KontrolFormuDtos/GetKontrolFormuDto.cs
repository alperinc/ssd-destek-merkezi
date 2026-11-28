namespace Orion_GKK_Api_Service.Dtos.KontrolFormuDtos
{
    public class GetKontrolFormuDto
    {
        public int kf_id { get; set; }
        public DateTime kf_tarih { get; set; }
        public string kf_urunkodu { get; set; }
        public string kf_urunadi { get; set; }
        public string kf_musteri { get; set; }
        public int kf_partiadedi { get; set; }
        public int kf_isemrino { get; set; }
        public string kf_kontroleden { get; set; }
        public string kf_statü { get; set; }
        public string kf_islemsonuc { get; set; }
        public DateTime kf_islemtarihi { get; set; }

        public string isemri_kodu { get; set; }
        public string isemri_adi { get; set; }
    }
}
