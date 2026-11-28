namespace Orion_GKK_Api_Service.Dtos.KontrolTanimDtos
{
    public class GetByIDKontrolTanimDto
    {
        public int kt_id { get; set; }
        public int kt_stokid { get; set; }
        public string kt_tanim { get; set; }
        public string kt_kabulkriteri { get; set; }
        public int kt_sartliesik { get; set; }
        public int kt_redesik { get; set; }
        public DateTime kt_tarih { get; set; }
        public bool kt_statu { get; set; }
        public string kt_foto1 { get; set; }
        public string kt_aciklama { get; set; }
      
    }
}
