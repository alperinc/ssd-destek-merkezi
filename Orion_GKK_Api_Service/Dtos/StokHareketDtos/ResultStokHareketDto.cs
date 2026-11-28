namespace Orion_GKK_Api_Service.Dtos.StokHareketDtos
{
    public class ResultStokHareketDto
    {
        public int sh_id { get; set; }
        public int sh_stokid { get; set; }
        public int sh_miktar { get; set; }
        public DateTime sh_tarih { get; set; }
        public string s_adi { get; set; }
        public string s_kod { get; set; }

        public string sh_tedarikci { get; set; }
    }
}
